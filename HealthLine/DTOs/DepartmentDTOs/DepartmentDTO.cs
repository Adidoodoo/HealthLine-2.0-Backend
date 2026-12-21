namespace HealthLine.DTOs.DepartmentDTOs
{
    public class DepartmentDTO
    {
        public long DepartmentId { get; init; }
        public long HospitalId { get; init; }
        public required string DepartmentName { get; init; }
        public required string QueuePrefix { get; init; }
        public bool IsAcceptingQueue { get; init; }
        public int? DailyQueueLimit { get; init; }
        public int StaffCount { get; init; }
        public DateTime CreatedAt { get; init; }
    }
}
