using System.ComponentModel.DataAnnotations;

namespace HealthLine.DTOs.PatientDTOs
{
    public class UpdateWalkInPatientDTO
    {
        [StringLength(100)]
        public string? FirstName { get; set; }

        [StringLength(100)]
        public string? MiddleName { get; set; }

        [StringLength(100)]
        public string? LastName { get; set; }

        [RegularExpression(@"^(09\d{9})?$", ErrorMessage = "Mobile number must be 11 digits starting with 09, or empty to remove it.")]
        public string? PatientMobileNumber { get; set; }

        public DateOnly? Birthdate { get; set; }

        public string? Sex { get; set; }
    }
}
