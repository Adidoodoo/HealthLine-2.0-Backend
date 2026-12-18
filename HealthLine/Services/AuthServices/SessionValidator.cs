using HealthLine.Models.Constants;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;

namespace HealthLine.Services.AuthServices
{
    public static class SessionValidator
    {
        public const string SessionRevokedHeader = "X-Session-Revoked";
        private const string SessionRevokedKey = "SessionRevoked";

        public static async Task OnTokenValidated(TokenValidatedContext context)
        {
            var principal = context.Principal;
            if (principal == null || !long.TryParse(principal.FindFirst(ClaimsGetter.AccountIdClaim)?.Value, out var accountId))
            {
                context.Fail("Invalid token claims");
                return;
            }

            var dbContext = context.HttpContext.RequestServices.GetRequiredService<DatabaseContext>();

            var current = await dbContext.Accounts
                .AsNoTracking()
                .Where(a => a.AccountId == accountId)
                .Select(a => new
                {
                    a.AccountStatus,
                    StaffId = a.StaffProfile != null ? (long?)a.StaffProfile.StaffId : null,
                    HospitalId = a.StaffProfile != null ? (long?)a.StaffProfile.HospitalId : null,
                    StaffStatus = a.StaffProfile != null ? a.StaffProfile.StaffStatus : null,
                    StaffRole = a.StaffProfile != null ? a.StaffProfile.StaffRole : null
                })
                .FirstOrDefaultAsync(context.HttpContext.RequestAborted);

            if (current == null || current.AccountStatus != AccountStatuses.Active)
            {
                Revoke(context, "Account is no longer active");
                return;
            }

            var tokenStaffId = principal.FindFirst(ClaimsGetter.StaffIdClaim)?.Value;
            if (tokenStaffId != null)
            {
                var stillSameStaff =
                    current.StaffStatus == StaffStatuses.Active &&
                    current.StaffId?.ToString() == tokenStaffId &&
                    current.HospitalId?.ToString() == principal.FindFirst(ClaimsGetter.HospitalIdClaim)?.Value &&
                    current.StaffRole != null &&
                    principal.IsInRole(current.StaffRole.Trim().ToLowerInvariant());

                if (!stillSameStaff)
                    Revoke(context, "Staff access has changed");
            }
        }

        public static Task OnChallenge(JwtBearerChallengeContext context)
        {
            if (context.HttpContext.Items.ContainsKey(SessionRevokedKey))
                context.Response.Headers[SessionRevokedHeader] = "true";

            return Task.CompletedTask;
        }

        private static void Revoke(TokenValidatedContext context, string reason)
        {
            context.HttpContext.Items[SessionRevokedKey] = true;
            context.Fail(reason);
        }
    }
}
