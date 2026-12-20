namespace HealthLine.DTOs.AuthDTOs
{
    public class StaffSummaryDTO
    {
        public long StaffId { get; init; }
        public long HospitalId { get; init; }
        public string? HospitalName { get; init; }
        public string? HospitalActivationStatus { get; init; }
        public long? DepartmentId { get; init; }
        public string? DepartmentName { get; init; }
        public required string StaffRole { get; init; }
        public required string StaffStatus { get; init; }
    }
}
