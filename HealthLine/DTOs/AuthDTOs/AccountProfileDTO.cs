namespace HealthLine.DTOs.AuthDTOs
{
    public class AccountProfileDTO
    {
        public long AccountId { get; init; }
        public required string Email { get; init; }
        public required string FirstName { get; init; }
        public string? MiddleName { get; init; }
        public required string LastName { get; init; }
        public required string AccountStatus { get; init; }

        public required IReadOnlyList<string> Roles { get; init; }

        public long? PatientId { get; init; }

        public StaffSummaryDTO? Staff { get; init; }
    }
}
