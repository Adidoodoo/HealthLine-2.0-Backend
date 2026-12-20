using System.ComponentModel.DataAnnotations;

namespace HealthLine.DTOs.ScheduleDTOs
{
    public class UpsertScheduleDTO
    {
        [Range(0, 6, ErrorMessage = "Day of week must be 0 (Sunday) to 6 (Saturday).")]
        public short DayOfWeek { get; set; }

        [Required]
        [RegularExpression(@"^([01]\d|2[0-3]):[0-5]\d(:[0-5]\d)?$", ErrorMessage = "Start time must be HH:mm or HH:mm:ss (24-hour).")]
        public string StartTime { get; set; } = string.Empty;

        [Required]
        [RegularExpression(@"^([01]\d|2[0-3]):[0-5]\d(:[0-5]\d)?$", ErrorMessage = "End time must be HH:mm or HH:mm:ss (24-hour).")]
        public string EndTime { get; set; } = string.Empty;
    }
}
