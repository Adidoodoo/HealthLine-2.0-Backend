using HealthLine.DTOs.AccountDTOs;
using HealthLine.DTOs.AuthDTOs;
using HealthLine.Models.Constants;
using HealthLine.Models.Entities;
using HealthLine.Services.AuthServices;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HealthLine.Services.AccountServices
{
    public class AccountService
    {
        private const string AdminOnlyMessage = "Only admins can edit staff accounts.";

        private readonly DatabaseContext dbContext;
        private readonly PasswordHasher<Account> passwordHasher = new();

        public AccountService(DatabaseContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<ServiceResult<AccountProfileDTO>> UpdateMyAccountAsync(UpdateMyAccountDTO dto, ClaimsGetter claims, CancellationToken ct = default)
        {
            var accountId = claims.AccountId;

            var account = await dbContext.Accounts
                .FirstOrDefaultAsync(a => a.AccountId == accountId, ct);

            if (account == null)
                return ServiceResult<AccountProfileDTO>.Fail(ServiceErrorType.NotFound, AccountNotFound(accountId));

            var emailChanging = dto.Email != null &&
                                AccountProfileService.NormalizeEmail(dto.Email) != account.Email;

            if (emailChanging)
            {
                if (string.IsNullOrEmpty(dto.CurrentPassword) ||
                    passwordHasher.VerifyHashedPassword(account, account.PasswordHash, dto.CurrentPassword) == PasswordVerificationResult.Failed)
                    return ServiceResult<AccountProfileDTO>.Fail(ServiceErrorType.Validation, "Your current password is required to change your email.");
            }

            var error = await ApplyChangesAsync(account, dto.FirstName, dto.MiddleName, dto.LastName, dto.Email, ct);
            if (error != null)
                return ServiceResult<AccountProfileDTO>.Fail(error.Value.Type, error.Value.Message);

            return await SaveAndReloadAsync(account, ct);
        }

        public async Task<ServiceResult<string>> ChangeMyPasswordAsync(ChangePasswordDTO dto, ClaimsGetter claims, CancellationToken ct = default)
        {
            var accountId = claims.AccountId;

            var account = await dbContext.Accounts
                .FirstOrDefaultAsync(a => a.AccountId == accountId, ct);

            if (account == null)
                return ServiceResult<string>.Fail(ServiceErrorType.NotFound, AccountNotFound(accountId));

            if (passwordHasher.VerifyHashedPassword(account, account.PasswordHash, dto.CurrentPassword) == PasswordVerificationResult.Failed)
                return ServiceResult<string>.Fail(ServiceErrorType.Validation, "Current password is incorrect.");

            if (dto.NewPassword == dto.CurrentPassword)
                return ServiceResult<string>.Fail(ServiceErrorType.Validation, "New password must be different from the current one.");

            account.PasswordHash = passwordHasher.HashPassword(account, dto.NewPassword);
            await dbContext.SaveChangesAsync(ct);

            return ServiceResult<string>.Ok("Password changed.");
        }

        public async Task<ServiceResult<AccountProfileDTO>> UpdateStaffAccountAsync(long accountId, UpdateStaffAccountDTO dto, ClaimsGetter claims, CancellationToken ct = default)
        {
            if (claims.Role != StaffRoles.Admin)
                return ServiceResult<AccountProfileDTO>.Fail(ServiceErrorType.Forbidden, AdminOnlyMessage);

            var hospitalCheck = await HospitalGuard.CheckActiveAsync(dbContext, claims.HospitalId, ct);
            if (hospitalCheck != null)
                return ServiceResult<AccountProfileDTO>.Fail(hospitalCheck.Value.Type, hospitalCheck.Value.Message);

            var account = await FindStaffAccountInMyHospitalAsync(accountId, claims, ct);

            if (account == null)
                return ServiceResult<AccountProfileDTO>.Fail(ServiceErrorType.NotFound, AccountNotFound(accountId));

            var error = await ApplyChangesAsync(account, dto.FirstName, dto.MiddleName, dto.LastName, dto.Email, ct);
            if (error != null)
                return ServiceResult<AccountProfileDTO>.Fail(error.Value.Type, error.Value.Message);

            return await SaveAndReloadAsync(account, ct);
        }

        public async Task<ServiceResult<string>> ResetStaffPasswordAsync(long accountId, ResetPasswordDTO dto, ClaimsGetter claims, CancellationToken ct = default)
        {
            if (claims.Role != StaffRoles.Admin)
                return ServiceResult<string>.Fail(ServiceErrorType.Forbidden, "Only admins can reset staff passwords.");

            var hospitalCheck = await HospitalGuard.CheckActiveAsync(dbContext, claims.HospitalId, ct);
            if (hospitalCheck != null)
                return ServiceResult<string>.Fail(hospitalCheck.Value.Type, hospitalCheck.Value.Message);

            if (accountId == claims.AccountId)
                return ServiceResult<string>.Fail(ServiceErrorType.Validation, "Use the change password endpoint for your own account.");

            var account = await FindStaffAccountInMyHospitalAsync(accountId, claims, ct);

            if (account == null)
                return ServiceResult<string>.Fail(ServiceErrorType.NotFound, AccountNotFound(accountId));

            account.PasswordHash = passwordHasher.HashPassword(account, dto.NewPassword);
            await dbContext.SaveChangesAsync(ct);

            return ServiceResult<string>.Ok("Password reset.");
        }

        private Task<Account?> FindStaffAccountInMyHospitalAsync(long accountId, ClaimsGetter claims, CancellationToken ct)
        {
            var hospitalId = claims.HospitalId;

            return dbContext.Accounts
                .FirstOrDefaultAsync(a => a.AccountId == accountId &&
                                          a.StaffProfile != null &&
                                          a.StaffProfile.HospitalId == hospitalId, ct);
        }

        private async Task<(ServiceErrorType Type, string Message)?> ApplyChangesAsync(
            Account account, string? firstName, string? middleName, string? lastName, string? email, CancellationToken ct)
        {
            if (firstName != null)
            {
                var trimmed = firstName.Trim();
                if (trimmed.Length == 0)
                    return (ServiceErrorType.Validation, "First name cannot be empty.");
                account.FirstName = trimmed;
            }

            if (lastName != null)
            {
                var trimmed = lastName.Trim();
                if (trimmed.Length == 0)
                    return (ServiceErrorType.Validation, "Last name cannot be empty.");
                account.LastName = trimmed;
            }

            if (middleName != null)
                account.MiddleName = string.IsNullOrWhiteSpace(middleName) ? null : middleName.Trim();

            if (email != null)
            {
                var normalized = AccountProfileService.NormalizeEmail(email);
                if (normalized != account.Email)
                {
                    var taken = await dbContext.Accounts
                        .AnyAsync(a => a.AccountId != account.AccountId && a.Email.ToLower() == normalized, ct);

                    if (taken)
                        return (ServiceErrorType.Conflict, EmailTaken);

                    account.Email = normalized;
                }
            }

            return null;
        }

        private async Task<ServiceResult<AccountProfileDTO>> SaveAndReloadAsync(Account account, CancellationToken ct)
        {
            try
            {
                await dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex) when (DbErrors.IsUniqueViolation(ex))
            {
                return ServiceResult<AccountProfileDTO>.Fail(ServiceErrorType.Conflict, EmailTaken);
            }

            var reloaded = await AccountProfileService.LoadAccountWithRoles(dbContext.Accounts)
                .FirstAsync(a => a.AccountId == account.AccountId, ct);

            return ServiceResult<AccountProfileDTO>.Ok(AccountProfileService.ToProfileDto(reloaded));
        }

        private const string EmailTaken = "An account with this email already exists.";

        private static string AccountNotFound(long accountId) => $"Account with ID {accountId} does not exist.";
    }
}
