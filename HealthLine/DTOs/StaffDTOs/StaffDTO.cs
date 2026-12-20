namespace HealthLine.DTOs.StaffDTOs
{
    public class StaffDTO
    {
        public long StaffId { get; init; }
        public long AccountId { get; init; }
        public required string Email { get; init; }
        public required string FirstName { get; init; }
        public string? MiddleName { get; init; }
        public required string LastName { get; init; }
        public long HospitalId { get; init; }
        public string? HospitalName { get; init; }
        public long? DepartmentId { get; init; }
        public string? DepartmentName { get; init; }
        public required string StaffRole { get; init; }
        public string? StaffMobileNumber { get; init; }
        public required string StaffStatus { get; init; }
        public DateTime CreatedAt { get; init; }
    }
}
