using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthLine.Models.Entities
{
    [Table("staff_profiles")]
    public class StaffProfile
    {
        [Key]
        public long StaffId { get; set; }

        public DateTime CreatedAt { get; set; }

        public long AccountId { get; set; }
        public long HospitalId { get; set; }
        public long? DepartmentId { get; set; }

        public required string StaffRole { get; set; }
        public string? StaffMobileNumber { get; set; }

        public string StaffStatus { get; set; } = Constants.StaffStatuses.Active;

        public Account? Account { get; set; }
        public Hospital? Hospital { get; set; }
        public Department? Department { get; set; }
        public ICollection<StaffSchedule> Schedules { get; set; } = new List<StaffSchedule>();
    }
}
