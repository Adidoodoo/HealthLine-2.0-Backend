using System.ComponentModel.DataAnnotations;

namespace HealthLine.DTOs.AccountDTOs
{
    public class UpdateMyAccountDTO
    {
        [StringLength(100)]
        public string? FirstName { get; set; }

        [StringLength(100)]
        public string? MiddleName { get; set; }

        [StringLength(100)]
        public string? LastName { get; set; }

        [EmailAddress, StringLength(254)]
        public string? Email { get; set; }

        public string? CurrentPassword { get; set; }
    }
}
