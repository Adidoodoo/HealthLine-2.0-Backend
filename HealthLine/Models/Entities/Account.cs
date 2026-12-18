using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HealthLine.Models.Entities
{
    [Table("accounts")]
    public class Account
    {
        [Key]
        public long AccountId { get; set; }

        public DateTime CreatedAt { get; set; }

        public required string Email { get; set; }
        public required string PasswordHash { get; set; }

        public required string FirstName { get; set; }
        public string? MiddleName { get; set; }
        public required string LastName { get; set; }

        public string AccountStatus { get; set; } = Constants.AccountStatuses.Active;

        public StaffProfile? StaffProfile { get; set; }
        public PatientProfile? PatientProfile { get; set; }
    }
}
