using System.ComponentModel.DataAnnotations;

namespace HealthLine.DTOs.PatientDTOs
{
    public class UpdatePatientProfileDTO
    {
        [RegularExpression(@"^09\d{9}$", ErrorMessage = "Mobile number must be 11 digits starting with 09.")]
        public string? PatientMobileNumber { get; set; }

        public DateOnly? Birthdate { get; set; }
        public string? Sex { get; set; }
    }
}
