using System.Security.Claims;
using System.Text;
using HealthLine.Models.Entities;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace HealthLine.Services.AuthServices
{
    public class JwtGenerationService
    {
        private const int DefaultExpiryMinutes = 480;

        private readonly IConfiguration configuration;

        public JwtGenerationService(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public (string Token, DateTime ExpiresAt) GenerateJwt(Account account)
        {
            var expiresAt = DateTime.UtcNow.AddMinutes(
                configuration.GetValue<int?>("JwtConfig:ExpiryMinutes") ?? DefaultExpiryMinutes);

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, account.AccountId.ToString()),
                new(ClaimsGetter.AccountIdClaim, account.AccountId.ToString()),
                new(ClaimsGetter.EmailClaim, account.Email),
                new(ClaimsGetter.NameClaim, $"{account.FirstName} {account.LastName}")
            };

            foreach (var role in AccountProfileService.GetRoles(account))
                claims.Add(new Claim(ClaimsGetter.RoleClaim, role));

            var staff = AccountProfileService.ActiveStaff(account);
            if (staff != null)
            {
                claims.Add(new Claim(ClaimsGetter.StaffIdClaim, staff.StaffId.ToString()));
                claims.Add(new Claim(ClaimsGetter.HospitalIdClaim, staff.HospitalId.ToString()));
            }

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(configuration["JwtConfig:Key"]!));

            var descriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Issuer = configuration["JwtConfig:Issuer"],
                Audience = configuration["JwtConfig:Audience"],
                Expires = expiresAt,
                SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
            };

            var token = new JsonWebTokenHandler().CreateToken(descriptor);
            return (token, expiresAt);
        }
    }
}
