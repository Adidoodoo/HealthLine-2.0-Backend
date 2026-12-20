using System.ComponentModel.DataAnnotations;

namespace HealthLine.DTOs.AuthDTOs
{
    public class RegisterDTO
    {
        [Required, EmailAddress, StringLength(254)]
        public string Email { get; set; } = string.Empty;

        [Required, StringLength(128, MinimumLength = 8, ErrorMessage = "Password must be 8 to 128 characters.")]
        public string Password { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [StringLength(100)]
        public string? MiddleName { get; set; }

        [Required, StringLength(100)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [RegularExpression(@"^09\d{9}$", ErrorMessage = "Mobile number must be 11 digits starting with 09.")]
        public string PatientMobileNumber { get; set; } = string.Empty;

        public DateOnly? Birthdate { get; set; }

        [StringLength(10)]
        public string? Sex { get; set; }
    }
}
