using HealthLine.DTOs.AuthDTOs;
using HealthLine.Models.Entities;
using HealthLine.Services.PatientServices;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace HealthLine.Services.AuthServices
{
    public class RegistrationService
    {
        private readonly DatabaseContext dbContext;
        private readonly PasswordHasher<Account> passwordHasher = new();

        public RegistrationService(DatabaseContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<ServiceResult<AccountProfileDTO>> RegisterAsync(RegisterDTO dto, CancellationToken ct = default)
        {
            var email = AccountProfileService.NormalizeEmail(dto.Email);
            var firstName = dto.FirstName.Trim();
            var lastName = dto.LastName.Trim();
            var middleName = string.IsNullOrWhiteSpace(dto.MiddleName) ? null : dto.MiddleName.Trim();

            if (firstName.Length == 0 || lastName.Length == 0)
                return ServiceResult<AccountProfileDTO>.Fail(ServiceErrorType.Validation, "First and last name are required.");

            var sex = PatientProfileService.NormalizeSex(dto.Sex);
            var patientDetailsError = PatientProfileService.ValidatePatientDetails(dto.Birthdate, sex);
            if (patientDetailsError != null)
                return ServiceResult<AccountProfileDTO>.Fail(ServiceErrorType.Validation, patientDetailsError);

            var emailTaken = await dbContext.Accounts
                .AnyAsync(a => a.Email.ToLower() == email, ct);

            if (emailTaken)
                return EmailTaken();

            var account = new Account
            {
                Email = email,
                PasswordHash = string.Empty,
                FirstName = firstName,
                MiddleName = middleName,
                LastName = lastName,
                PatientProfile = new PatientProfile
                {
                    PatientMobileNumber = dto.PatientMobileNumber.Trim(),
                    Birthdate = dto.Birthdate,
                    Sex = sex
                }
            };
            account.PasswordHash = passwordHasher.HashPassword(account, dto.Password);

            dbContext.Accounts.Add(account);

            try
            {
                await dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
            {
                return EmailTaken();
            }

            return ServiceResult<AccountProfileDTO>.Ok(AccountProfileService.ToProfileDto(account));
        }

        private static ServiceResult<AccountProfileDTO> EmailTaken() =>
            ServiceResult<AccountProfileDTO>.Fail(ServiceErrorType.Conflict, "An account with this email already exists.");
    }
}
