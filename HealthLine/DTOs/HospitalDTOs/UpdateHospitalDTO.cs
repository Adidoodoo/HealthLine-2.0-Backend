using System.ComponentModel.DataAnnotations;

namespace HealthLine.DTOs.HospitalDTOs
{
    public class UpdateHospitalDTO
    {
        [Range(0, 100000, ErrorMessage = "Daily queue limit must be 1 or more, or 0 to remove the limit.")]
        public int? DailyQueueLimit { get; set; }
    }
}
