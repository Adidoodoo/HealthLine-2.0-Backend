using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthLine.Models.Entities
{
    [Table("hospitals")]
    public class Hospital
    {
        [Key]
        public long HospitalId { get; set; }

        public DateTime CreatedAt { get; set; }

        public required string HospitalName { get; set; }
        public string? HospitalAddress { get; set; }
        public string? HospitalContactNumber { get; set; }

        public string HospitalActivationStatus { get; set; } = Constants.HospitalActivationStatuses.Pending;

        public int? DailyQueueLimit { get; set; }

        public ICollection<StaffProfile> StaffProfiles { get; set; } = new List<StaffProfile>();
        public ICollection<Department> Departments { get; set; } = new List<Department>();
    }
}
