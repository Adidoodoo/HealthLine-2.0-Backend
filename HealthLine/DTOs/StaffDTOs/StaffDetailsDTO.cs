using HealthLine.DTOs.ScheduleDTOs;

namespace HealthLine.DTOs.StaffDTOs
{
    public class StaffDetailsDTO
    {
        public required StaffDTO Staff { get; init; }
        public required IReadOnlyList<ScheduleDTO> Schedules { get; init; }
    }
}
