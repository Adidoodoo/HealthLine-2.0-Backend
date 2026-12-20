using HealthLine.DTOs.PatientDTOs;
using HealthLine.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace HealthLine.Services.PatientServices
{
    public class PatientProfileService
    {
        private static readonly TimeSpan ManilaOffset = TimeSpan.FromHours(8);

        private readonly DatabaseContext dbContext;

        public PatientProfileService(DatabaseContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<ServiceResult<PatientProfileDTO>> GetMyPatientProfileAsync(ClaimsGetter claims, CancellationToken ct = default)
        {
            var dto = await LoadPatientDtoAsync(claims.AccountId, ct);

            if (dto == null)
                return ServiceResult<PatientProfileDTO>.Fail(ServiceErrorType.NotFound, "You don't have a patient profile yet.");

            return ServiceResult<PatientProfileDTO>.Ok(dto);
        }

        public async Task<ServiceResult<PatientProfileDTO>> CreateMyPatientProfileAsync(CreatePatientProfileDTO dto, ClaimsGetter claims, CancellationToken ct = default)
        {
            var accountId = claims.AccountId;

            var alreadyExists = await dbContext.PatientProfiles
                .AnyAsync(p => p.AccountId == accountId, ct);

            if (alreadyExists)
                return ServiceResult<PatientProfileDTO>.Fail(ServiceErrorType.Conflict, "You already have a patient profile.");

            var sex = NormalizeSex(dto.Sex);
            var error = ValidatePatientDetails(dto.Birthdate, sex);
            if (error != null)
                return ServiceResult<PatientProfileDTO>.Fail(ServiceErrorType.Validation, error);

            dbContext.PatientProfiles.Add(new PatientProfile
            {
                AccountId = accountId,
                PatientMobileNumber = dto.PatientMobileNumber.Trim(),
                Birthdate = dto.Birthdate,
                Sex = sex
            });

            try
            {
                await dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex) when (DbErrors.IsUniqueViolation(ex))
            {
                return ServiceResult<PatientProfileDTO>.Fail(ServiceErrorType.Conflict, "You already have a patient profile.");
            }

            return ServiceResult<PatientProfileDTO>.Ok((await LoadPatientDtoAsync(accountId, ct))!);
        }

        public async Task<ServiceResult<PatientProfileDTO>> UpdateMyPatientProfileAsync(UpdatePatientProfileDTO dto, ClaimsGetter claims, CancellationToken ct = default)
        {
            var accountId = claims.AccountId;

            var patient = await dbContext.PatientProfiles
                .FirstOrDefaultAsync(p => p.AccountId == accountId, ct);

            if (patient == null)
                return ServiceResult<PatientProfileDTO>.Fail(ServiceErrorType.NotFound, "You don't have a patient profile yet.");

            var sex = dto.Sex != null ? NormalizeSex(dto.Sex) : patient.Sex;
            var birthdate = dto.Birthdate ?? patient.Birthdate;

            var error = ValidatePatientDetails(birthdate, sex);
            if (error != null)
                return ServiceResult<PatientProfileDTO>.Fail(ServiceErrorType.Validation, error);

            if (dto.PatientMobileNumber != null)
                patient.PatientMobileNumber = dto.PatientMobileNumber.Trim();

            patient.Birthdate = birthdate;
            patient.Sex = sex;

            await dbContext.SaveChangesAsync(ct);

            return ServiceResult<PatientProfileDTO>.Ok((await LoadPatientDtoAsync(accountId, ct))!);
        }

        public static string? NormalizeSex(string? sex) =>
            string.IsNullOrWhiteSpace(sex) ? null : sex.Trim().ToLowerInvariant();

        public static string? ValidatePatientDetails(DateOnly? birthdate, string? normalizedSex)
        {
            if (birthdate.HasValue)
            {
                var today = TodayInManila();

                if (birthdate.Value > today)
                    return "Birthdate can't be in the future.";
            }

            return null;
        }

        private async Task<PatientProfileDTO?> LoadPatientDtoAsync(long accountId, CancellationToken ct)
        {
            var patient = await dbContext.PatientProfiles
                .AsNoTracking()
                .Include(p => p.Account)
                .FirstOrDefaultAsync(p => p.AccountId == accountId, ct);

            return patient == null ? null : ToDto(patient);
        }

        private static PatientProfileDTO ToDto(PatientProfile patient)
        {
            var account = patient.Account!;

            return new PatientProfileDTO
            {
                PatientId = patient.PatientId,
                AccountId = patient.AccountId,
                Email = account.Email,
                FirstName = account.FirstName,
                MiddleName = account.MiddleName,
                LastName = account.LastName,
                PatientMobileNumber = patient.PatientMobileNumber,
                Birthdate = patient.Birthdate,
                Age = patient.Birthdate.HasValue ? CalculateAge(patient.Birthdate.Value) : null,
                Sex = patient.Sex,
                CreatedAt = patient.CreatedAt
            };
        }

        private static int CalculateAge(DateOnly birthdate)
        {
            var today = TodayInManila();
            var age = today.Year - birthdate.Year;
            if (birthdate > today.AddYears(-age))
                age--;
            return age;
        }

        private static DateOnly TodayInManila() =>
            DateOnly.FromDateTime(DateTime.UtcNow + ManilaOffset);
    }
}
