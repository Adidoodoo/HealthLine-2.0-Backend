using HealthLine.DTOs.AuthDTOs;
using HealthLine.Models.Constants;
using HealthLine.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace HealthLine.Services.AuthServices
{
    public class AccountProfileService
    {
        private readonly DatabaseContext dbContext;

        public AccountProfileService(DatabaseContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<ServiceResult<AccountProfileDTO>> GetProfileAsync(long accountId, CancellationToken ct = default)
        {
            var account = await LoadAccountWithRoles(dbContext.Accounts)
                .FirstOrDefaultAsync(a => a.AccountId == accountId, ct);

            if (account == null)
                return ServiceResult<AccountProfileDTO>.Fail(ServiceErrorType.NotFound, "Account not found.");

            return ServiceResult<AccountProfileDTO>.Ok(ToProfileDto(account));
        }

        public static IQueryable<Account> LoadAccountWithRoles(IQueryable<Account> accounts) =>
            accounts
                .AsNoTracking()
                .Include(a => a.PatientProfile)
                .Include(a => a.StaffProfile)
                    .ThenInclude(s => s!.Hospital);

        public static StaffProfile? ActiveStaff(Account account) =>
            account.StaffProfile is { StaffStatus: StaffStatuses.Active } staff ? staff : null;

        public static List<string> GetRoles(Account account)
        {
            var roles = new List<string> { Roles.Patient };

            var staff = ActiveStaff(account);
            if (staff != null)
            {
                roles.Add(Roles.Staff);

                var staffRole = staff.StaffRole.Trim().ToLowerInvariant();
                if (staffRole.Length > 0 && !roles.Contains(staffRole))
                    roles.Add(staffRole);
            }

            return roles;
        }

        public static AccountProfileDTO ToProfileDto(Account account)
        {
            var staff = account.StaffProfile;

            return new AccountProfileDTO
            {
                AccountId = account.AccountId,
                Email = account.Email,
                FirstName = account.FirstName,
                MiddleName = account.MiddleName,
                LastName = account.LastName,
                AccountStatus = account.AccountStatus,
                Roles = GetRoles(account),
                PatientId = account.PatientProfile?.PatientId,
                Staff = staff == null ? null : new StaffSummaryDTO
                {
                    StaffId = staff.StaffId,
                    HospitalId = staff.HospitalId,
                    HospitalName = staff.Hospital?.HospitalName,
                    HospitalActivationStatus = staff.Hospital?.HospitalActivationStatus,
                    StaffRole = staff.StaffRole,
                    StaffStatus = staff.StaffStatus
                }
            };
        }

        public static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();
    }
}
