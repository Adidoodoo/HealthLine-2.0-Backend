namespace HealthLine.DTOs.AuthDTOs
{
    public class LoginResponseDTO
    {
        public required string AccessToken { get; init; }
        public DateTime ExpiresAt { get; init; }
        public required AccountProfileDTO Account { get; init; }
    }
}
