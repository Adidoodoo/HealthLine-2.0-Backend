using System.ComponentModel.DataAnnotations;

namespace HealthLine.DTOs.DepartmentDTOs
{
    public class CreateDepartmentDTO
    {
        [Required, StringLength(100)]
        public string DepartmentName { get; set; } = string.Empty;

        [Required]
        [RegularExpression(@"^\s*[A-Za-z0-9]{1,10}\s*$", ErrorMessage = "Queue prefix must be 1 to 10 letters or numbers.")]
        public string QueuePrefix { get; set; } = string.Empty;

        public bool IsAcceptingQueue { get; set; } = true;

        [Range(1, 100000, ErrorMessage = "Daily queue limit must be at least 1, or left empty for no limit.")]
        public int? DailyQueueLimit { get; set; }
    }
}
