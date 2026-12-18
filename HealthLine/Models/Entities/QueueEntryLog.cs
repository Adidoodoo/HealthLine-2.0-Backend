using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthLine.Models.Entities
{
    [Table("queue_entry_logs")]
    public class QueueEntryLog
    {
        [Key]
        public long LogId { get; set; }

        public DateTime CreatedAt { get; set; }

        public long QueueEntryId { get; set; }

        public long? StaffId { get; set; }

        public string? OldStatus { get; set; }
        public required string NewStatus { get; set; }

        public QueueEntry? QueueEntry { get; set; }
        public StaffProfile? Staff { get; set; }
    }
}
