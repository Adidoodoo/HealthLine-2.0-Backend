using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthLine.Models.Entities
{
    [Table("queue_entries")]
    public class QueueEntry
    {
        [Key]
        public long QueueEntryId { get; set; }

        public DateTime CreatedAt { get; set; }

        public long PatientId { get; set; }
        public long DepartmentId { get; set; }

        public DateOnly QueueDate { get; set; }

        public int QueueNumber { get; set; }

        public string QueueStatus { get; set; } = Constants.QueueStatuses.Waiting;

        public string? VisitReason { get; set; }
        public string? ServiceCounter { get; set; }
        public long? ServedByStaffId { get; set; }

        public DateTime? CalledAt { get; set; }
        public DateTime? ServedAt { get; set; }
        public DateTime? FinishedAt { get; set; }

        public PatientProfile? Patient { get; set; }
        public Department? Department { get; set; }
        public StaffProfile? ServedByStaff { get; set; }
        public ICollection<QueueEntryLog> Logs { get; set; } = new List<QueueEntryLog>();
    }
}
