using HealthLine.DTOs.HospitalDTOs;
using HealthLine.Models.Constants;
using HealthLine.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace HealthLine.Services.HospitalServices
{
    public class HospitalService
    {
        private readonly DatabaseContext dbContext;

        public HospitalService(DatabaseContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<ServiceResult<HospitalDTO>>  GetHospitalProfileAsync(ClaimsGetter claims, CancellationToken ct = default)
        {
            if (claims.Role == Roles.Patient)
                return ServiceResult<HospitalDTO>.Fail(ServiceErrorType.Forbidden, "Only hospital staff can view their hospital.");

            var hospitalId = claims.HospitalId;

            var hospital = await dbContext.Hospitals
                .AsNoTracking()
                .FirstOrDefaultAsync(h => h.HospitalId == hospitalId, ct);

            if (hospital == null)
                return ServiceResult<HospitalDTO>.Fail(ServiceErrorType.NotFound, "Hospital not found.");

            return ServiceResult<HospitalDTO>.Ok(ToDto(hospital));
        }

        public async Task<ServiceResult<HospitalDTO>> UpdateHospitalInfoAsync(UpdateHospitalDTO dto, ClaimsGetter claims, CancellationToken ct = default)
        {
            if (claims.Role != StaffRoles.Admin)
                return ServiceResult<HospitalDTO>.Fail(ServiceErrorType.Forbidden, "Only admins can change hospital settings.");

            var hospitalCheck = await HospitalGuard.CheckActiveAsync(dbContext, claims.HospitalId, ct);
            if (hospitalCheck != null)
                return ServiceResult<HospitalDTO>.Fail(hospitalCheck.Value.Type, hospitalCheck.Value.Message);

            var hospitalId = claims.HospitalId;

            var hospital = await dbContext.Hospitals
                .FirstAsync(h => h.HospitalId == hospitalId, ct);

            if (dto.DailyQueueLimit.HasValue)
                hospital.DailyQueueLimit = dto.DailyQueueLimit.Value == 0 ? null : dto.DailyQueueLimit.Value;

            await dbContext.SaveChangesAsync(ct);

            return ServiceResult<HospitalDTO>.Ok(ToDto(hospital));
        }

        private static HospitalDTO ToDto(Hospital hospital) => new()
        {
            HospitalId = hospital.HospitalId,
            HospitalName = hospital.HospitalName,
            HospitalAddress = hospital.HospitalAddress,
            HospitalContactNumber = hospital.HospitalContactNumber,
            HospitalActivationStatus = hospital.HospitalActivationStatus,
            DailyQueueLimit = hospital.DailyQueueLimit,
            CreatedAt = hospital.CreatedAt
        };
    }
}
