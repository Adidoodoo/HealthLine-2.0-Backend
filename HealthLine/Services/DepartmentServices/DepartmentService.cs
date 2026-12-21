using System.Linq.Expressions;
using HealthLine.DTOs.DepartmentDTOs;
using HealthLine.Models.Constants;
using HealthLine.Models.Entities;
using HealthLine.Services.StaffServices;
using Microsoft.EntityFrameworkCore;

namespace HealthLine.Services.DepartmentServices
{
    public class DepartmentService
    {
        private const string StaffOnlyMessage = "Only hospital staff can manage departments.";

        private readonly DatabaseContext dbContext;

        public DepartmentService(DatabaseContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public static readonly Expression<Func<Department, DepartmentDTO>> ToDepartmentDto = d => new DepartmentDTO
        {
            DepartmentId = d.DepartmentId,
            HospitalId = d.HospitalId,
            DepartmentName = d.DepartmentName,
            QueuePrefix = d.QueuePrefix,
            IsAcceptingQueue = d.IsAcceptingQueue,
            DailyQueueLimit = d.DailyQueueLimit,
            StaffCount = d.StaffProfiles.Count(),
            CreatedAt = d.CreatedAt
        };

        public static string DepartmentNotFound(long departmentId) =>
            $"Department with ID {departmentId} does not exist.";

        public static string NormalizePrefix(string prefix) => prefix.Trim().ToUpperInvariant();

        public async Task<ServiceResult<List<DepartmentDTO>>> GetDepartmentsAsync(ClaimsGetter claims, CancellationToken ct = default)
        {
            if (claims.Role == Roles.Patient)
                return ServiceResult<List<DepartmentDTO>>.Fail(ServiceErrorType.Forbidden, StaffOnlyMessage);

            var hospitalCheck = await HospitalGuard.CheckActiveAsync(dbContext, claims.HospitalId, ct);
            if (hospitalCheck != null)
                return ServiceResult<List<DepartmentDTO>>.Fail(hospitalCheck.Value.Type, hospitalCheck.Value.Message);

            var hospitalId = claims.HospitalId;

            var departments = await dbContext.Departments
                .AsNoTracking()
                .Where(d => d.HospitalId == hospitalId)
                .OrderBy(d => d.DepartmentName)
                .Select(ToDepartmentDto)
                .ToListAsync(ct);

            return ServiceResult<List<DepartmentDTO>>.Ok(departments);
        }

        public async Task<ServiceResult<DepartmentDetailsDTO>> GetDepartmentAsync(long departmentId, ClaimsGetter claims, CancellationToken ct = default)
        {
            if (claims.Role == Roles.Patient)
                return ServiceResult<DepartmentDetailsDTO>.Fail(ServiceErrorType.Forbidden, StaffOnlyMessage);

            var hospitalCheck = await HospitalGuard.CheckActiveAsync(dbContext, claims.HospitalId, ct);
            if (hospitalCheck != null)
                return ServiceResult<DepartmentDetailsDTO>.Fail(hospitalCheck.Value.Type, hospitalCheck.Value.Message);

            var hospitalId = claims.HospitalId;

            var department = await dbContext.Departments
                .AsNoTracking()
                .Where(d => d.DepartmentId == departmentId && d.HospitalId == hospitalId)
                .Select(ToDepartmentDto)
                .FirstOrDefaultAsync(ct);

            if (department == null)
                return ServiceResult<DepartmentDetailsDTO>.Fail(ServiceErrorType.NotFound, DepartmentNotFound(departmentId));

            var staff = await dbContext.StaffProfiles
                .AsNoTracking()
                .Where(s => s.DepartmentId == departmentId)
                .OrderBy(s => s.Account!.LastName)
                .ThenBy(s => s.Account!.FirstName)
                .Select(StaffService.ToStaffDto)
                .ToListAsync(ct);

            return ServiceResult<DepartmentDetailsDTO>.Ok(new DepartmentDetailsDTO
            {
                Department = department,
                Staff = staff
            });
        }

        public async Task<ServiceResult<DepartmentDTO>> CreateDepartmentAsync(CreateDepartmentDTO dto, ClaimsGetter claims, CancellationToken ct = default)
        {
            if (claims.Role == Roles.Patient)
                return ServiceResult<DepartmentDTO>.Fail(ServiceErrorType.Forbidden, StaffOnlyMessage);

            var hospitalCheck = await HospitalGuard.CheckActiveAsync(dbContext, claims.HospitalId, ct);
            if (hospitalCheck != null)
                return ServiceResult<DepartmentDTO>.Fail(hospitalCheck.Value.Type, hospitalCheck.Value.Message);

            var hospitalId = claims.HospitalId;
            var name = dto.DepartmentName.Trim();
            var prefix = NormalizePrefix(dto.QueuePrefix);

            if (name.Length == 0)
                return ServiceResult<DepartmentDTO>.Fail(ServiceErrorType.Validation, "Department name is required.");

            var conflict = await FindConflictAsync(hospitalId, null, name, prefix, ct);
            if (conflict != null)
                return ServiceResult<DepartmentDTO>.Fail(ServiceErrorType.Conflict, conflict);

            var department = new Department
            {
                HospitalId = hospitalId,
                DepartmentName = name,
                QueuePrefix = prefix,
                IsAcceptingQueue = dto.IsAcceptingQueue,
                DailyQueueLimit = dto.DailyQueueLimit
            };

            dbContext.Departments.Add(department);

            try
            {
                await dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex) when (DbErrors.IsUniqueViolation(ex))
            {
                return ServiceResult<DepartmentDTO>.Fail(ServiceErrorType.Conflict, $"A department named \"{name}\" already exists in this hospital.");
            }

            return await ReloadAsync(department.DepartmentId, ct);
        }

        public async Task<ServiceResult<DepartmentDTO>> UpdateDepartmentAsync(long departmentId, UpdateDepartmentDTO dto, ClaimsGetter claims, CancellationToken ct = default)
        {
            if (claims.Role == Roles.Patient)
                return ServiceResult<DepartmentDTO>.Fail(ServiceErrorType.Forbidden, StaffOnlyMessage);

            var hospitalCheck = await HospitalGuard.CheckActiveAsync(dbContext, claims.HospitalId, ct);
            if (hospitalCheck != null)
                return ServiceResult<DepartmentDTO>.Fail(hospitalCheck.Value.Type, hospitalCheck.Value.Message);

            var hospitalId = claims.HospitalId;

            var department = await dbContext.Departments
                .FirstOrDefaultAsync(d => d.DepartmentId == departmentId && d.HospitalId == hospitalId, ct);

            if (department == null)
                return ServiceResult<DepartmentDTO>.Fail(ServiceErrorType.NotFound, DepartmentNotFound(departmentId));

            string? newName = null;
            if (dto.DepartmentName != null)
            {
                newName = dto.DepartmentName.Trim();
                if (newName.Length == 0)
                    return ServiceResult<DepartmentDTO>.Fail(ServiceErrorType.Validation, "Department name cannot be empty.");
            }

            var newPrefix = dto.QueuePrefix != null ? NormalizePrefix(dto.QueuePrefix) : null;

            var conflict = await FindConflictAsync(hospitalId, departmentId, newName, newPrefix, ct);
            if (conflict != null)
                return ServiceResult<DepartmentDTO>.Fail(ServiceErrorType.Conflict, conflict);

            if (newName != null)
                department.DepartmentName = newName;

            if (newPrefix != null)
                department.QueuePrefix = newPrefix;

            if (dto.IsAcceptingQueue.HasValue)
                department.IsAcceptingQueue = dto.IsAcceptingQueue.Value;

            if (dto.DailyQueueLimit.HasValue)
                department.DailyQueueLimit = dto.DailyQueueLimit.Value == 0 ? null : dto.DailyQueueLimit.Value;

            try
            {
                await dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex) when (DbErrors.IsUniqueViolation(ex))
            {
                return ServiceResult<DepartmentDTO>.Fail(ServiceErrorType.Conflict, $"A department named \"{newName}\" already exists in this hospital.");
            }

            return await ReloadAsync(departmentId, ct);
        }

        public async Task<ServiceResult<bool>> DeleteDepartmentAsync(long departmentId, ClaimsGetter claims, CancellationToken ct = default)
        {
            if (claims.Role == Roles.Patient)
                return ServiceResult<bool>.Fail(ServiceErrorType.Forbidden, StaffOnlyMessage);

            var hospitalCheck = await HospitalGuard.CheckActiveAsync(dbContext, claims.HospitalId, ct);
            if (hospitalCheck != null)
                return ServiceResult<bool>.Fail(hospitalCheck.Value.Type, hospitalCheck.Value.Message);

            var hospitalId = claims.HospitalId;

            var department = await dbContext.Departments
                .FirstOrDefaultAsync(d => d.DepartmentId == departmentId && d.HospitalId == hospitalId, ct);

            if (department == null)
                return ServiceResult<bool>.Fail(ServiceErrorType.NotFound, DepartmentNotFound(departmentId));

            var hasQueueHistory = await dbContext.QueueEntries
                .AnyAsync(q => q.DepartmentId == departmentId, ct);

            if (hasQueueHistory)
                return QueueHistoryConflict();

            dbContext.Departments.Remove(department);

            try
            {
                await dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex) when (DbErrors.IsForeignKeyViolation(ex))
            {
                return QueueHistoryConflict();
            }

            return ServiceResult<bool>.Ok(true);
        }

        private static ServiceResult<bool> QueueHistoryConflict() =>
            ServiceResult<bool>.Fail(ServiceErrorType.Conflict,
                "This department has queue history and can't be deleted. Set isAcceptingQueue to false instead.");

        private async Task<string?> FindConflictAsync(long hospitalId, long? excludeDepartmentId, string? name, string? prefix, CancellationToken ct)
        {
            var siblings = dbContext.Departments
                .AsNoTracking()
                .Where(d => d.HospitalId == hospitalId && d.DepartmentId != excludeDepartmentId);

            if (name != null)
            {
                var lowered = name.ToLower();
                if (await siblings.AnyAsync(d => d.DepartmentName.ToLower() == lowered, ct))
                    return $"A department named \"{name}\" already exists in this hospital.";
            }

            if (prefix != null && await siblings.AnyAsync(d => d.QueuePrefix == prefix, ct))
                return $"The queue prefix \"{prefix}\" is already used by another department in this hospital.";

            return null;
        }

        private async Task<ServiceResult<DepartmentDTO>> ReloadAsync(long departmentId, CancellationToken ct)
        {
            var dto = await dbContext.Departments
                .AsNoTracking()
                .Where(d => d.DepartmentId == departmentId)
                .Select(ToDepartmentDto)
                .FirstAsync(ct);

            return ServiceResult<DepartmentDTO>.Ok(dto);
        }
    }
}
