using System.ComponentModel.DataAnnotations;

namespace HealthLine.DTOs.StaffDTOs
{
    public class UpdateStaffDTO
    {
        [StringLength(50)]
        public string? StaffRole { get; set; }

        [StringLength(20)]
        public string? StaffMobileNumber { get; set; }
    }
}
