using HealthLine.DTOs.AuthDTOs;
using HealthLine.Models.Constants;
using HealthLine.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HealthLine.Services.AuthServices
{
    public class LoginService
    {
        private const string InvalidCredentials = "Invalid email or password.";

        private static readonly string DummyHash =
            new PasswordHasher<Account>().HashPassword(null!, "timing-equalizer-not-a-real-password");

        private readonly DatabaseContext dbContext;
        private readonly JwtGenerationService jwtGenerationService;
        private readonly PasswordHasher<Account> passwordHasher = new();

        public LoginService(DatabaseContext dbContext, JwtGenerationService jwtGenerationService)
        {
            this.dbContext = dbContext;
            this.jwtGenerationService = jwtGenerationService;
        }

        public async Task<ServiceResult<LoginResponseDTO>> LoginAsync(LoginDTO dto, CancellationToken ct = default)
        {
            var email = AccountProfileService.NormalizeEmail(dto.Email);

            var account = await AccountProfileService.LoadAccountWithRoles(dbContext.Accounts)
                .FirstOrDefaultAsync(a => a.Email.ToLower() == email, ct);

            if (account == null)
            {
                passwordHasher.VerifyHashedPassword(null!, DummyHash, dto.Password);
                return Fail(ServiceErrorType.Unauthorized, InvalidCredentials);
            }

            var verification = passwordHasher.VerifyHashedPassword(account, account.PasswordHash, dto.Password);

            if (verification == PasswordVerificationResult.Failed)
                return Fail(ServiceErrorType.Unauthorized, InvalidCredentials);

            if (account.AccountStatus != AccountStatuses.Active)
                return Fail(ServiceErrorType.Forbidden, $"This account is {account.AccountStatus}. Contact support.");

            if (verification == PasswordVerificationResult.SuccessRehashNeeded)
                await UpgradePasswordHashAsync(account.AccountId, dto.Password, ct);

            var (token, expiresAt) = jwtGenerationService.GenerateJwt(account);

            return ServiceResult<LoginResponseDTO>.Ok(new LoginResponseDTO
            {
                AccessToken = token,
                ExpiresAt = expiresAt,
                Account = AccountProfileService.ToProfileDto(account)
            });
        }

        private async Task UpgradePasswordHashAsync(long accountId, string password, CancellationToken ct)
        {
            var tracked = await dbContext.Accounts.FirstAsync(a => a.AccountId == accountId, ct);
            tracked.PasswordHash = passwordHasher.HashPassword(tracked, password);
            await dbContext.SaveChangesAsync(ct);
        }

        private static ServiceResult<LoginResponseDTO> Fail(ServiceErrorType type, string message) =>
            ServiceResult<LoginResponseDTO>.Fail(type, message);
    }
}
