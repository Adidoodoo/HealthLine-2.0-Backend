using HealthLine.DTOs.PatientDTOs;
using HealthLine.Models.Constants;
using HealthLine.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace HealthLine.Services.PatientServices
{
    public class WalkInPatientService
    {
        private const string StaffOnlyMessage = "Only hospital staff can manage walk-in patients.";

        private readonly DatabaseContext dbContext;

        public WalkInPatientService(DatabaseContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<ServiceResult<PatientProfileDTO>> CreateWalkInAsync(CreateWalkInPatientDTO dto, ClaimsGetter claims, CancellationToken ct = default)
        {
            if (claims.Role == Roles.Patient)
                return ServiceResult<PatientProfileDTO>.Fail(ServiceErrorType.Forbidden, StaffOnlyMessage);

            var hospitalCheck = await HospitalGuard.CheckActiveAsync(dbContext, claims.HospitalId, ct);
            if (hospitalCheck != null)
                return ServiceResult<PatientProfileDTO>.Fail(hospitalCheck.Value.Type, hospitalCheck.Value.Message);

            var firstName = dto.FirstName.Trim();
            var lastName = dto.LastName.Trim();

            if (firstName.Length == 0 || lastName.Length == 0)
                return ServiceResult<PatientProfileDTO>.Fail(ServiceErrorType.Validation, "First and last name are required.");

            var sex = PatientProfileService.NormalizeSex(dto.Sex);
            var error = PatientProfileService.ValidatePatientDetails(dto.Birthdate, sex);
            if (error != null)
                return ServiceResult<PatientProfileDTO>.Fail(ServiceErrorType.Validation, error);

            var patient = new PatientProfile
            {
                WalkInHospitalId = claims.HospitalId,
                WalkInFirstName = firstName,
                WalkInMiddleName = NormalizeOptional(dto.MiddleName),
                WalkInLastName = lastName,
                PatientMobileNumber = NormalizeOptional(dto.PatientMobileNumber),
                Birthdate = dto.Birthdate,
                Sex = sex
            };

            dbContext.PatientProfiles.Add(patient);
            await dbContext.SaveChangesAsync(ct);

            return ServiceResult<PatientProfileDTO>.Ok(PatientProfileService.ToDto(patient));
        }

        public async Task<ServiceResult<List<PatientProfileDTO>>> GetWalkInsAsync(string? search, ClaimsGetter claims, CancellationToken ct = default)
        {
            if (claims.Role == Roles.Patient)
                return ServiceResult<List<PatientProfileDTO>>.Fail(ServiceErrorType.Forbidden, StaffOnlyMessage);

            var hospitalCheck = await HospitalGuard.CheckActiveAsync(dbContext, claims.HospitalId, ct);
            if (hospitalCheck != null)
                return ServiceResult<List<PatientProfileDTO>>.Fail(hospitalCheck.Value.Type, hospitalCheck.Value.Message);

            var hospitalId = claims.HospitalId;

            var query = dbContext.PatientProfiles
                .AsNoTracking()
                .Where(p => p.AccountId == null && p.WalkInHospitalId == hospitalId);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var pattern = $"%{search.Trim()}%";
                query = query.Where(p =>
                    EF.Functions.ILike(p.WalkInFirstName!, pattern) ||
                    EF.Functions.ILike(p.WalkInLastName!, pattern) ||
                    (p.PatientMobileNumber != null && EF.Functions.ILike(p.PatientMobileNumber, pattern)));
            }

            var patients = await query
                .OrderBy(p => p.WalkInLastName)
                .ThenBy(p => p.WalkInFirstName)
                .ToListAsync(ct);

            return ServiceResult<List<PatientProfileDTO>>.Ok(patients.Select(PatientProfileService.ToDto).ToList());
        }

        public async Task<ServiceResult<PatientProfileDTO>> GetWalkInAsync(long patientId, ClaimsGetter claims, CancellationToken ct = default)
        {
            if (claims.Role == Roles.Patient)
                return ServiceResult<PatientProfileDTO>.Fail(ServiceErrorType.Forbidden, StaffOnlyMessage);

            var hospitalCheck = await HospitalGuard.CheckActiveAsync(dbContext, claims.HospitalId, ct);
            if (hospitalCheck != null)
                return ServiceResult<PatientProfileDTO>.Fail(hospitalCheck.Value.Type, hospitalCheck.Value.Message);

            var patient = await FindWalkInAsync(patientId, claims.HospitalId, tracked: false, ct);
            if (patient == null)
                return ServiceResult<PatientProfileDTO>.Fail(ServiceErrorType.NotFound, WalkInNotFound(patientId));

            return ServiceResult<PatientProfileDTO>.Ok(PatientProfileService.ToDto(patient));
        }

        public async Task<ServiceResult<PatientProfileDTO>> UpdateWalkInAsync(long patientId, UpdateWalkInPatientDTO dto, ClaimsGetter claims, CancellationToken ct = default)
        {
            if (claims.Role == Roles.Patient)
                return ServiceResult<PatientProfileDTO>.Fail(ServiceErrorType.Forbidden, StaffOnlyMessage);

            var hospitalCheck = await HospitalGuard.CheckActiveAsync(dbContext, claims.HospitalId, ct);
            if (hospitalCheck != null)
                return ServiceResult<PatientProfileDTO>.Fail(hospitalCheck.Value.Type, hospitalCheck.Value.Message);

            var patient = await FindWalkInAsync(patientId, claims.HospitalId, tracked: true, ct);
            if (patient == null)
                return ServiceResult<PatientProfileDTO>.Fail(ServiceErrorType.NotFound, WalkInNotFound(patientId));

            if (dto.FirstName != null)
            {
                var firstName = dto.FirstName.Trim();
                if (firstName.Length == 0)
                    return ServiceResult<PatientProfileDTO>.Fail(ServiceErrorType.Validation, "First name cannot be empty.");
                patient.WalkInFirstName = firstName;
            }

            if (dto.LastName != null)
            {
                var lastName = dto.LastName.Trim();
                if (lastName.Length == 0)
                    return ServiceResult<PatientProfileDTO>.Fail(ServiceErrorType.Validation, "Last name cannot be empty.");
                patient.WalkInLastName = lastName;
            }

            if (dto.MiddleName != null)
                patient.WalkInMiddleName = NormalizeOptional(dto.MiddleName);

            if (dto.PatientMobileNumber != null)
                patient.PatientMobileNumber = NormalizeOptional(dto.PatientMobileNumber);

            var sex = dto.Sex != null ? PatientProfileService.NormalizeSex(dto.Sex) : patient.Sex;
            var birthdate = dto.Birthdate ?? patient.Birthdate;

            var error = PatientProfileService.ValidatePatientDetails(birthdate, sex);
            if (error != null)
                return ServiceResult<PatientProfileDTO>.Fail(ServiceErrorType.Validation, error);

            patient.Sex = sex;
            patient.Birthdate = birthdate;

            await dbContext.SaveChangesAsync(ct);

            return ServiceResult<PatientProfileDTO>.Ok(PatientProfileService.ToDto(patient));
        }

        private Task<PatientProfile?> FindWalkInAsync(long patientId, long hospitalId, bool tracked, CancellationToken ct)
        {
            var query = tracked ? dbContext.PatientProfiles : dbContext.PatientProfiles.AsNoTracking();

            return query.FirstOrDefaultAsync(p =>
                p.PatientId == patientId &&
                p.AccountId == null &&
                p.WalkInHospitalId == hospitalId, ct);
        }

        private static string WalkInNotFound(long patientId) =>
            $"Walk-in patient with ID {patientId} does not exist.";

        private static string? NormalizeOptional(string? value) =>
            string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
