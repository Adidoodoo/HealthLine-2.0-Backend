namespace HealthLine.DTOs.HospitalDTOs
{
    public class HospitalDTO
    {
        public long HospitalId { get; init; }
        public required string HospitalName { get; init; }
        public string? HospitalAddress { get; init; }
        public string? HospitalContactNumber { get; init; }
        public required string HospitalActivationStatus { get; init; }
        public int? DailyQueueLimit { get; init; }
        public DateTime CreatedAt { get; init; }
    }
}
