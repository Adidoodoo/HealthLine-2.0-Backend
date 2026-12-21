using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthLine.Models.Entities
{
    [Table("patient_profiles")]
    public class PatientProfile
    {
        [Key]
        public long PatientId { get; set; }

        public DateTime CreatedAt { get; set; }

        public long? AccountId { get; set; }

        public long? WalkInHospitalId { get; set; }
        public string? WalkInFirstName { get; set; }
        public string? WalkInMiddleName { get; set; }
        public string? WalkInLastName { get; set; }

        public string? PatientMobileNumber { get; set; }
        public DateOnly? Birthdate { get; set; }
        public string? Sex { get; set; }

        public Account? Account { get; set; }
        public Hospital? WalkInHospital { get; set; }
        public ICollection<QueueEntry> QueueEntries { get; set; } = new List<QueueEntry>();
    }
}
