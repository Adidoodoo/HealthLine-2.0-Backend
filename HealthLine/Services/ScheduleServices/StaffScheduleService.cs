using System.Globalization;
using HealthLine.DTOs.ScheduleDTOs;
using HealthLine.Models.Constants;
using HealthLine.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace HealthLine.Services.ScheduleServices
{
    public class StaffScheduleService
    {
        private static readonly string[] TimeFormats = { "HH:mm", "HH:mm:ss" };

        private const string StaffOnlyMessage = "Only hospital staff can manage schedules.";

        private readonly DatabaseContext dbContext;

        public StaffScheduleService(DatabaseContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public static ScheduleDTO ToScheduleDto(StaffSchedule schedule) => new()
        {
            ScheduleId = schedule.ScheduleId,
            DayOfWeek = schedule.DayOfWeek,
            DayName = ((System.DayOfWeek)schedule.DayOfWeek).ToString(),
            StartTime = FormatTime(schedule.StartTime),
            EndTime = FormatTime(schedule.EndTime),
            CrossesMidnight = schedule.EndTime < schedule.StartTime
        };

        public static async Task<List<ScheduleDTO>> LoadSchedulesAsync(DatabaseContext dbContext, long staffId, CancellationToken ct)
        {
            var schedules = await dbContext.StaffSchedules
                .AsNoTracking()
                .Where(s => s.StaffId == staffId)
                .OrderBy(s => s.DayOfWeek)
                .ThenBy(s => s.StartTime)
                .ToListAsync(ct);

            return schedules.Select(ToScheduleDto).ToList();
        }

        public async Task<ServiceResult<List<ScheduleDTO>>> GetMySchedulesAsync(ClaimsGetter claims, CancellationToken ct = default)
        {
            if (claims.Role == Roles.Patient)
                return ServiceResult<List<ScheduleDTO>>.Fail(ServiceErrorType.Forbidden, StaffOnlyMessage);

            var hospitalCheck = await HospitalGuard.CheckActiveAsync(dbContext, claims.HospitalId, ct);
            if (hospitalCheck != null)
                return ServiceResult<List<ScheduleDTO>>.Fail(hospitalCheck.Value.Type, hospitalCheck.Value.Message);

            var schedules = await LoadSchedulesAsync(dbContext, claims.StaffId, ct);
            return ServiceResult<List<ScheduleDTO>>.Ok(schedules);
        }

        public async Task<ServiceResult<ScheduleDTO>> AddScheduleAsync(UpsertScheduleDTO dto, ClaimsGetter claims, CancellationToken ct = default)
        {
            if (claims.Role == Roles.Patient)
                return ServiceResult<ScheduleDTO>.Fail(ServiceErrorType.Forbidden, StaffOnlyMessage);

            var hospitalCheck = await HospitalGuard.CheckActiveAsync(dbContext, claims.HospitalId, ct);
            if (hospitalCheck != null)
                return ServiceResult<ScheduleDTO>.Fail(hospitalCheck.Value.Type, hospitalCheck.Value.Message);

            var schedule = new StaffSchedule
            {
                StaffId = claims.StaffId,
                DayOfWeek = dto.DayOfWeek,
                StartTime = ParseTime(dto.StartTime),
                EndTime = ParseTime(dto.EndTime)
            };

            dbContext.StaffSchedules.Add(schedule);
            await dbContext.SaveChangesAsync(ct);

            return ServiceResult<ScheduleDTO>.Ok(ToScheduleDto(schedule));
        }

        public async Task<ServiceResult<ScheduleDTO>> UpdateScheduleAsync(long scheduleId, UpsertScheduleDTO dto, ClaimsGetter claims, CancellationToken ct = default)
        {
            if (claims.Role == Roles.Patient)
                return ServiceResult<ScheduleDTO>.Fail(ServiceErrorType.Forbidden, StaffOnlyMessage);

            var hospitalCheck = await HospitalGuard.CheckActiveAsync(dbContext, claims.HospitalId, ct);
            if (hospitalCheck != null)
                return ServiceResult<ScheduleDTO>.Fail(hospitalCheck.Value.Type, hospitalCheck.Value.Message);

            var schedule = await FindMyScheduleAsync(scheduleId, claims, ct);
            if (schedule == null)
                return ServiceResult<ScheduleDTO>.Fail(ServiceErrorType.NotFound, ScheduleNotFound(scheduleId));

            schedule.DayOfWeek = dto.DayOfWeek;
            schedule.StartTime = ParseTime(dto.StartTime);
            schedule.EndTime = ParseTime(dto.EndTime);

            await dbContext.SaveChangesAsync(ct);

            return ServiceResult<ScheduleDTO>.Ok(ToScheduleDto(schedule));
        }

        public async Task<ServiceResult<bool>> DeleteScheduleAsync(long scheduleId, ClaimsGetter claims, CancellationToken ct = default)
        {
            if (claims.Role == Roles.Patient)
                return ServiceResult<bool>.Fail(ServiceErrorType.Forbidden, StaffOnlyMessage);

            var hospitalCheck = await HospitalGuard.CheckActiveAsync(dbContext, claims.HospitalId, ct);
            if (hospitalCheck != null)
                return ServiceResult<bool>.Fail(hospitalCheck.Value.Type, hospitalCheck.Value.Message);

            var schedule = await FindMyScheduleAsync(scheduleId, claims, ct);
            if (schedule == null)
                return ServiceResult<bool>.Fail(ServiceErrorType.NotFound, ScheduleNotFound(scheduleId));

            dbContext.StaffSchedules.Remove(schedule);
            await dbContext.SaveChangesAsync(ct);

            return ServiceResult<bool>.Ok(true);
        }

        private Task<StaffSchedule?> FindMyScheduleAsync(long scheduleId, ClaimsGetter claims, CancellationToken ct)
        {
            var staffId = claims.StaffId;
            return dbContext.StaffSchedules
                .FirstOrDefaultAsync(s => s.ScheduleId == scheduleId && s.StaffId == staffId, ct);
        }

        private static string ScheduleNotFound(long scheduleId) =>
            $"Schedule with ID {scheduleId} does not exist.";

        private static TimeOnly ParseTime(string value) =>
            TimeOnly.ParseExact(value.Trim(), TimeFormats, CultureInfo.InvariantCulture);

        private static string FormatTime(TimeOnly time) =>
            time.ToString(time.Second == 0 ? "HH:mm" : "HH:mm:ss", CultureInfo.InvariantCulture);
    }
}
