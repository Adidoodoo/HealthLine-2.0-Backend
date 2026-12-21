namespace HealthLine.DTOs.PatientDTOs
{
    public class PatientProfileDTO
    {
        public long PatientId { get; init; }
        public long? AccountId { get; init; }
        public bool IsWalkIn { get; init; }
        public long? WalkInHospitalId { get; init; }
        public string? Email { get; init; }
        public required string FirstName { get; init; }
        public string? MiddleName { get; init; }
        public required string LastName { get; init; }
        public string? PatientMobileNumber { get; init; }
        public DateOnly? Birthdate { get; init; }
        public int? Age { get; init; }
        public string? Sex { get; init; }
        public DateTime CreatedAt { get; init; }
    }
}
