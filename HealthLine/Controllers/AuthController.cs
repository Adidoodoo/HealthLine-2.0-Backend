using HealthLine.DTOs.AuthDTOs;
using HealthLine.Services;
using HealthLine.Services.AuthServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthLine.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly RegistrationService registrationService;
        private readonly LoginService loginService;
        private readonly AccountProfileService accountProfileService;

        public AuthController(RegistrationService registrationService, LoginService loginService, AccountProfileService accountProfileService)
        {
            this.registrationService = registrationService;
            this.loginService = loginService;
            this.accountProfileService = accountProfileService;
        }

        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDTO dto, CancellationToken ct)
        {
            var result = await registrationService.RegisterAsync(dto, ct);

            if (!result.Success)
                return this.ToProblem(result);

            return Ok(result.Data);
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO dto, CancellationToken ct)
        {
            var result = await loginService.LoginAsync(dto, ct);

            if (!result.Success)
                return this.ToProblem(result);

            return Ok(result.Data);
        }

        [HttpGet("profile")]
        public async Task<IActionResult> Me(CancellationToken ct)
        {
            var claims = new ClaimsGetter(User);
            var result = await accountProfileService.GetProfileAsync(claims.AccountId, ct);

            if (!result.Success)
                return this.ToProblem(result);

            return Ok(result.Data);
        }
    }
}
