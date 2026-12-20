using System.ComponentModel.DataAnnotations;

namespace HealthLine.DTOs.AccountDTOs
{
    public class ChangePasswordDTO
    {
        [Required]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required, StringLength(128, MinimumLength = 8, ErrorMessage = "Password must be 8 to 128 characters.")]
        public string NewPassword { get; set; } = string.Empty;
    }
}
