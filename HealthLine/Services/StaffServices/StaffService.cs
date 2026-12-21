using System.Linq.Expressions;
using HealthLine.DTOs.StaffDTOs;
using HealthLine.Models.Constants;
using HealthLine.Models.Entities;
using HealthLine.Services.AuthServices;
using HealthLine.Services.DepartmentServices;
using HealthLine.Services.ScheduleServices;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HealthLine.Services.StaffServices
{
    public class StaffService
    {
        private const string AdminOnlyMessage = "Only admins can create or modify staff accounts.";
        private const string StaffOnlyMessage = "Only hospital staff can view staff records.";

        private readonly DatabaseContext dbContext;
        private readonly PasswordHasher<Account> passwordHasher = new();

        public StaffService(DatabaseContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public static readonly Expression<Func<StaffProfile, StaffDTO>> ToStaffDto = s => new StaffDTO
        {
            StaffId = s.StaffId,
            AccountId = s.AccountId,
            Email = s.Account!.Email,
            FirstName = s.Account!.FirstName,
            MiddleName = s.Account!.MiddleName,
            LastName = s.Account!.LastName,
            HospitalId = s.HospitalId,
            HospitalName = s.Hospital!.HospitalName,
            DepartmentId = s.DepartmentId,
            DepartmentName = s.Department != null ? s.Department.DepartmentName : null,
            StaffRole = s.StaffRole,
            StaffMobileNumber = s.StaffMobileNumber,
            StaffStatus = s.StaffStatus,
            CreatedAt = s.CreatedAt
        };

        public static string StaffNotFound(long staffId) => $"Staff with ID {staffId} does not exist.";

        public static string HospitalNotFound(long hospitalId) => $"Hospital with ID {hospitalId} does not exist.";

        public async Task<ServiceResult<StaffDTO>> CreateStaffAsync(CreateStaffDTO dto, ClaimsGetter claims, CancellationToken ct = default)
        {
            if (claims.Role != StaffRoles.Admin)
                return ServiceResult<StaffDTO>.Fail(ServiceErrorType.Forbidden, AdminOnlyMessage);

            var hospitalCheck = await HospitalGuard.CheckActiveAsync(dbContext, claims.HospitalId, ct);
            if (hospitalCheck != null)
                return ServiceResult<StaffDTO>.Fail(hospitalCheck.Value.Type, hospitalCheck.Value.Message);

            var hospitalExists = await dbContext.Hospitals
                .AnyAsync(h => h.HospitalId == dto.HospitalId, ct);

            if (!hospitalExists)
                return Fail<StaffDTO>(ServiceErrorType.NotFound, HospitalNotFound(dto.HospitalId));

            if (claims.HospitalId != dto.HospitalId)
                return Fail<StaffDTO>(ServiceErrorType.Forbidden, "Admins can only add staff to their own hospital.");

            if (dto.DepartmentId.HasValue)
            {
                var departmentCheck = await CheckDepartmentAsync(dto.DepartmentId.Value, dto.HospitalId, ct);
                if (departmentCheck != null)
                    return Fail<StaffDTO>(departmentCheck.Value.Type, departmentCheck.Value.Message);
            }

            var staffRole = NormalizeRole(dto.StaffRole);
            if (staffRole.Length == 0)
                return Fail<StaffDTO>(ServiceErrorType.Validation, "Staff role is required.");

            var email = AccountProfileService.NormalizeEmail(dto.Email);

            var account = await dbContext.Accounts
                .Include(a => a.StaffProfile)
                .FirstOrDefaultAsync(a => a.Email.ToLower() == email, ct);

            if (account?.StaffProfile != null)
                return Fail<StaffDTO>(ServiceErrorType.Conflict, "This account already has a staff profile.");

            if (account == null)
            {
                var firstName = dto.FirstName?.Trim();
                var lastName = dto.LastName?.Trim();

                if (string.IsNullOrEmpty(dto.Password) || string.IsNullOrEmpty(firstName) || string.IsNullOrEmpty(lastName))
                    return Fail<StaffDTO>(ServiceErrorType.Validation,
                        "No account uses this email yet. Password, first name and last name are required to create one.");

                account = new Account
                {
                    Email = email,
                    PasswordHash = string.Empty,
                    FirstName = firstName,
                    MiddleName = string.IsNullOrWhiteSpace(dto.MiddleName) ? null : dto.MiddleName.Trim(),
                    LastName = lastName
                };
                account.PasswordHash = passwordHasher.HashPassword(account, dto.Password);
                dbContext.Accounts.Add(account);
            }

            var staff = new StaffProfile
            {
                Account = account,
                HospitalId = dto.HospitalId,
                DepartmentId = dto.DepartmentId,
                StaffRole = staffRole,
                StaffMobileNumber = NormalizeOptional(dto.StaffMobileNumber)
            };

            dbContext.StaffProfiles.Add(staff);

            try
            {
                await dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex) when (DbErrors.IsUniqueViolation(ex))
            {
                return Fail<StaffDTO>(ServiceErrorType.Conflict, "This account already has a staff profile, or the email was just registered.");
            }

            return ServiceResult<StaffDTO>.Ok(await LoadStaffDtoAsync(staff.StaffId, ct));
        }

        public async Task<ServiceResult<List<StaffDTO>>> GetStaffListAsync(ClaimsGetter claims, CancellationToken ct = default)
        {
            if (claims.Role == Roles.Patient)
                return ServiceResult<List<StaffDTO>>.Fail(ServiceErrorType.Forbidden, StaffOnlyMessage);

            var hospitalCheck = await HospitalGuard.CheckActiveAsync(dbContext, claims.HospitalId, ct);
            if (hospitalCheck != null)
                return ServiceResult<List<StaffDTO>>.Fail(hospitalCheck.Value.Type, hospitalCheck.Value.Message);

            var hospitalId = claims.HospitalId;

            var staff = await dbContext.StaffProfiles
                .AsNoTracking()
                .Where(s => s.HospitalId == hospitalId)
                .OrderBy(s => s.Account!.LastName)
                .ThenBy(s => s.Account!.FirstName)
                .Select(ToStaffDto)
                .ToListAsync(ct);

            return ServiceResult<List<StaffDTO>>.Ok(staff);
        }

        public async Task<ServiceResult<StaffDetailsDTO>> GetStaffAsync(long staffId, ClaimsGetter claims, CancellationToken ct = default)
        {
            if (claims.Role == Roles.Patient)
                return ServiceResult<StaffDetailsDTO>.Fail(ServiceErrorType.Forbidden, StaffOnlyMessage);

            var hospitalCheck = await HospitalGuard.CheckActiveAsync(dbContext, claims.HospitalId, ct);
            if (hospitalCheck != null)
                return ServiceResult<StaffDetailsDTO>.Fail(hospitalCheck.Value.Type, hospitalCheck.Value.Message);

            var hospitalId = claims.HospitalId;

            var staff = await dbContext.StaffProfiles
                .AsNoTracking()
                .Where(s => s.StaffId == staffId && s.HospitalId == hospitalId)
                .Select(ToStaffDto)
                .FirstOrDefaultAsync(ct);

            if (staff == null)
                return Fail<StaffDetailsDTO>(ServiceErrorType.NotFound, StaffNotFound(staffId));

            return ServiceResult<StaffDetailsDTO>.Ok(new StaffDetailsDTO
            {
                Staff = staff,
                Schedules = await StaffScheduleService.LoadSchedulesAsync(dbContext, staffId, ct)
            });
        }

        public async Task<ServiceResult<StaffDetailsDTO>> GetMyStaffAsync(ClaimsGetter claims, CancellationToken ct = default)
        {
            if (claims.Role == Roles.Patient)
                return ServiceResult<StaffDetailsDTO>.Fail(ServiceErrorType.Forbidden, StaffOnlyMessage);

            var hospitalCheck = await HospitalGuard.CheckActiveAsync(dbContext, claims.HospitalId, ct);
            if (hospitalCheck != null)
                return ServiceResult<StaffDetailsDTO>.Fail(hospitalCheck.Value.Type, hospitalCheck.Value.Message);

            return await GetStaffAsync(claims.StaffId, claims, ct);
        }

        public async Task<ServiceResult<StaffDTO>> UpdateStaffAsync(long staffId, UpdateStaffDTO dto, ClaimsGetter claims, CancellationToken ct = default)
        {
            if (claims.Role != StaffRoles.Admin)
                return ServiceResult<StaffDTO>.Fail(ServiceErrorType.Forbidden, AdminOnlyMessage);

            var hospitalCheck = await HospitalGuard.CheckActiveAsync(dbContext, claims.HospitalId, ct);
            if (hospitalCheck != null)
                return ServiceResult<StaffDTO>.Fail(hospitalCheck.Value.Type, hospitalCheck.Value.Message);

            var staff = await FindStaffInMyHospitalAsync(staffId, claims, ct);
            if (staff == null)
                return Fail<StaffDTO>(ServiceErrorType.NotFound, StaffNotFound(staffId));

            if (dto.StaffRole != null)
            {
                var staffRole = NormalizeRole(dto.StaffRole);
                if (staffRole.Length == 0)
                    return Fail<StaffDTO>(ServiceErrorType.Validation, "Staff role cannot be empty.");

                if (staffId == claims.StaffId && staffRole != staff.StaffRole)
                    return Fail<StaffDTO>(ServiceErrorType.Validation, "You can't change your own role. Ask another admin.");

                staff.StaffRole = staffRole;
            }

            if (dto.StaffMobileNumber != null)
                staff.StaffMobileNumber = NormalizeOptional(dto.StaffMobileNumber);

            await dbContext.SaveChangesAsync(ct);

            return ServiceResult<StaffDTO>.Ok(await LoadStaffDtoAsync(staffId, ct));
        }

        public async Task<ServiceResult<StaffDTO>> AssignDepartmentAsync(long staffId, AssignDepartmentDTO dto, ClaimsGetter claims, CancellationToken ct = default)
        {
            if (claims.Role != StaffRoles.Admin)
                return ServiceResult<StaffDTO>.Fail(ServiceErrorType.Forbidden, AdminOnlyMessage);

            var hospitalCheck = await HospitalGuard.CheckActiveAsync(dbContext, claims.HospitalId, ct);
            if (hospitalCheck != null)
                return ServiceResult<StaffDTO>.Fail(hospitalCheck.Value.Type, hospitalCheck.Value.Message);

            var staff = await FindStaffInMyHospitalAsync(staffId, claims, ct);
            if (staff == null)
                return Fail<StaffDTO>(ServiceErrorType.NotFound, StaffNotFound(staffId));

            if (dto.DepartmentId.HasValue)
            {
                var departmentCheck = await CheckDepartmentAsync(dto.DepartmentId.Value, staff.HospitalId, ct);
                if (departmentCheck != null)
                    return Fail<StaffDTO>(departmentCheck.Value.Type, departmentCheck.Value.Message);
            }

            staff.DepartmentId = dto.DepartmentId;
            await dbContext.SaveChangesAsync(ct);

            return ServiceResult<StaffDTO>.Ok(await LoadStaffDtoAsync(staffId, ct));
        }

        public Task<ServiceResult<StaffDTO>> DeactivateStaffAsync(long staffId, ClaimsGetter claims, CancellationToken ct = default) =>
            SetStaffStatusAsync(staffId, StaffStatuses.Inactive, claims, ct);

        public Task<ServiceResult<StaffDTO>> ReactivateStaffAsync(long staffId, ClaimsGetter claims, CancellationToken ct = default) =>
            SetStaffStatusAsync(staffId, StaffStatuses.Active, claims, ct);

        private async Task<ServiceResult<StaffDTO>> SetStaffStatusAsync(long staffId, string status, ClaimsGetter claims, CancellationToken ct)
        {
            if (claims.Role != StaffRoles.Admin)
                return ServiceResult<StaffDTO>.Fail(ServiceErrorType.Forbidden, AdminOnlyMessage);

            var hospitalCheck = await HospitalGuard.CheckActiveAsync(dbContext, claims.HospitalId, ct);
            if (hospitalCheck != null)
                return ServiceResult<StaffDTO>.Fail(hospitalCheck.Value.Type, hospitalCheck.Value.Message);

            if (status == StaffStatuses.Inactive && staffId == claims.StaffId)
                return Fail<StaffDTO>(ServiceErrorType.Validation, "You can't deactivate your own staff profile. Ask another admin.");

            var staff = await FindStaffInMyHospitalAsync(staffId, claims, ct);
            if (staff == null)
                return Fail<StaffDTO>(ServiceErrorType.NotFound, StaffNotFound(staffId));

            if (staff.StaffStatus != status)
            {
                staff.StaffStatus = status;
                await dbContext.SaveChangesAsync(ct);
            }

            return ServiceResult<StaffDTO>.Ok(await LoadStaffDtoAsync(staffId, ct));
        }

        private Task<StaffProfile?> FindStaffInMyHospitalAsync(long staffId, ClaimsGetter claims, CancellationToken ct)
        {
            var hospitalId = claims.HospitalId;
            return dbContext.StaffProfiles
                .FirstOrDefaultAsync(s => s.StaffId == staffId && s.HospitalId == hospitalId, ct);
        }

        private async Task<(ServiceErrorType Type, string Message)?> CheckDepartmentAsync(long departmentId, long hospitalId, CancellationToken ct)
        {
            var departmentHospitalId = await dbContext.Departments
                .Where(d => d.DepartmentId == departmentId)
                .Select(d => (long?)d.HospitalId)
                .FirstOrDefaultAsync(ct);

            if (departmentHospitalId == null)
                return (ServiceErrorType.NotFound, DepartmentService.DepartmentNotFound(departmentId));

            if (departmentHospitalId != hospitalId)
                return (ServiceErrorType.Validation, $"Department with ID {departmentId} does not belong to hospital {hospitalId}.");

            return null;
        }

        private Task<StaffDTO> LoadStaffDtoAsync(long staffId, CancellationToken ct) =>
            dbContext.StaffProfiles
                .AsNoTracking()
                .Where(s => s.StaffId == staffId)
                .Select(ToStaffDto)
                .FirstAsync(ct);

        private static string NormalizeRole(string role) => role.Trim().ToLowerInvariant();

        private static string? NormalizeOptional(string? value) =>
            string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        private static ServiceResult<T> Fail<T>(ServiceErrorType type, string message) =>
            ServiceResult<T>.Fail(type, message);
    }
}
