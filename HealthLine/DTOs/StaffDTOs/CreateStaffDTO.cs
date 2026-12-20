using System.ComponentModel.DataAnnotations;

namespace HealthLine.DTOs.StaffDTOs
{
    public class CreateStaffDTO
    {
        [Required, EmailAddress, StringLength(254)]
        public string Email { get; set; } = string.Empty;

        [StringLength(128, MinimumLength = 8, ErrorMessage = "Password must be 8 to 128 characters.")]
        public string? Password { get; set; }

        [StringLength(100)]
        public string? FirstName { get; set; }

        [StringLength(100)]
        public string? MiddleName { get; set; }

        [StringLength(100)]
        public string? LastName { get; set; }

        [Range(1, long.MaxValue, ErrorMessage = "Hospital ID is required.")]
        public long HospitalId { get; set; }

        [Range(1, long.MaxValue, ErrorMessage = "Department ID must be a positive number.")]
        public long? DepartmentId { get; set; }

        [Required, StringLength(50)]
        public string StaffRole { get; set; } = string.Empty;

        [StringLength(20)]
        public string? StaffMobileNumber { get; set; }
    }
}
