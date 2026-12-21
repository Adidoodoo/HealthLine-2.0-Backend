using System.ComponentModel.DataAnnotations;

namespace HealthLine.DTOs.DepartmentDTOs
{
    public class UpdateDepartmentDTO
    {
        [StringLength(100)]
        public string? DepartmentName { get; set; }

        [RegularExpression(@"^\s*[A-Za-z0-9]{1,10}\s*$", ErrorMessage = "Queue prefix must be 1 to 10 letters or numbers.")]
        public string? QueuePrefix { get; set; }

        public bool? IsAcceptingQueue { get; set; }

        [Range(0, 100000, ErrorMessage = "Daily queue limit must be 1 or more, or 0 to remove the limit.")]
        public int? DailyQueueLimit { get; set; }
    }
}
