using HealthLine.DTOs.AccountDTOs;
using HealthLine.Services;
using HealthLine.Services.AccountServices;
using Microsoft.AspNetCore.Mvc;

namespace HealthLine.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly AccountService accountService;

        public AccountController(AccountService accountService)
        {
            this.accountService = accountService;
        }

        [HttpPatch("profile")]
        public async Task<IActionResult> UpdateMyAccount([FromBody] UpdateMyAccountDTO dto, CancellationToken ct)
        {
            var result = await accountService.UpdateMyAccountAsync(dto, new ClaimsGetter(User), ct);

            if (!result.Success)
                return this.ToProblem(result);

            return Ok(result.Data);
        }

        [HttpPatch("profile/password")]
        public async Task<IActionResult> ChangeMyPassword([FromBody] ChangePasswordDTO dto, CancellationToken ct)
        {
            var result = await accountService.ChangeMyPasswordAsync(dto, new ClaimsGetter(User), ct);

            if (!result.Success)
                return this.ToProblem(result);

            return Ok(new { message = result.Data });
        }

        [HttpPatch("{id:int}")]
        public async Task<IActionResult> UpdateStaffAccount(long id, [FromBody] UpdateStaffAccountDTO dto, CancellationToken ct)
        {
            var result = await accountService.UpdateStaffAccountAsync(id, dto, new ClaimsGetter(User), ct);

            if (!result.Success)
                return this.ToProblem(result);

            return Ok(result.Data);
        }

        [HttpPatch("{id:int}/password")]
        public async Task<IActionResult> ResetStaffPassword(long id, [FromBody] ResetPasswordDTO dto, CancellationToken ct)
        {
            var result = await accountService.ResetStaffPasswordAsync(id, dto, new ClaimsGetter(User), ct);

            if (!result.Success)
                return this.ToProblem(result);

            return Ok(new { message = result.Data });
        }
    }
}
