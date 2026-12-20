namespace HealthLine.DTOs.ScheduleDTOs
{
    public class ScheduleDTO
    {
        public long ScheduleId { get; init; }
        public short DayOfWeek { get; init; }
        public required string DayName { get; init; }
        public required string StartTime { get; init; }
        public required string EndTime { get; init; }
        public bool CrossesMidnight { get; init; }
    }
}
