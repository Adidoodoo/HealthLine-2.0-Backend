using System.Security.Claims;
using HealthLine.Models.Constants;

namespace HealthLine.Services
{
    public class ClaimsGetter
    {
        public const string AccountIdClaim = "account_id";
        public const string StaffIdClaim = "staff_id";
        public const string HospitalIdClaim = "hospital_id";
        public const string EmailClaim = "email";
        public const string NameClaim = "name";
        public const string RoleClaim = "role";

        private readonly ClaimsPrincipal user;

        public ClaimsGetter(ClaimsPrincipal user) => this.user = user;

        public long AccountId =>
            ParseOptional(AccountIdClaim)
            ?? throw new UnauthorizedAccessException("Account ID claim missing");

        public long? StaffId => ParseOptional(StaffIdClaim);

        public long? HospitalId => ParseOptional(HospitalIdClaim);

        public string Email =>
            user.FindFirst(EmailClaim)?.Value
            ?? throw new UnauthorizedAccessException("Email claim missing");

        public string Name => user.FindFirst(NameClaim)?.Value ?? string.Empty;

        public bool IsStaff => user.IsInRole(Roles.Staff);

        public bool HasRole(string role) => user.IsInRole(role);

        private long? ParseOptional(string claimType) =>
            long.TryParse(user.FindFirst(claimType)?.Value, out var value) ? value : null;
    }
}
