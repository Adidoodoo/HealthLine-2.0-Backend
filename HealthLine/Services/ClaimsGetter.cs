using System.Security.Claims;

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

        public string Role =>
            user.FindFirst(RoleClaim)?.Value
            ?? throw new UnauthorizedAccessException("Role claim missing");

        public long AccountId => ParseRequired(AccountIdClaim, "Account ID claim missing");

        public long StaffId => ParseRequired(StaffIdClaim, "Staff ID claim missing");

        public long HospitalId => ParseRequired(HospitalIdClaim, "Hospital ID claim missing");

        public string Email =>
            user.FindFirst(EmailClaim)?.Value
            ?? throw new UnauthorizedAccessException("Email claim missing");

        public string Name =>
            user.FindFirst(NameClaim)?.Value
            ?? throw new UnauthorizedAccessException("Name claim missing");

        private long ParseRequired(string claimType, string errorMessage) =>
            long.TryParse(user.FindFirst(claimType)?.Value, out var value)
                ? value
                : throw new UnauthorizedAccessException(errorMessage);
    }
}
