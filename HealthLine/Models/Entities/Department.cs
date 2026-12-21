using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthLine.Models.Entities
{
    [Table("departments")]
    public class Department
    {
        [Key]
        public long DepartmentId { get; set; }

        public DateTime CreatedAt { get; set; }

        public long HospitalId { get; set; }

        public required string DepartmentName { get; set; }

        public required string QueuePrefix { get; set; }

        public bool IsAcceptingQueue { get; set; } = true;

        public int? DailyQueueLimit { get; set; }

        public Hospital? Hospital { get; set; }
        public ICollection<StaffProfile> StaffProfiles { get; set; } = new List<StaffProfile>();
        public ICollection<QueueEntry> QueueEntries { get; set; } = new List<QueueEntry>();
    }
}
