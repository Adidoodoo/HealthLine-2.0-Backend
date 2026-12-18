using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthLine.Models.Entities
{
    [Table("staff_schedules")]
    public class StaffSchedule
    {
        [Key]
        public long ScheduleId { get; set; }

        public long StaffId { get; set; }

        public short DayOfWeek { get; set; }

        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }

        public StaffProfile? Staff { get; set; }
    }
}
