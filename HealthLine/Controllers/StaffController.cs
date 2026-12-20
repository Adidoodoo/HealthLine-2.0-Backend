using HealthLine.DTOs.StaffDTOs;
using HealthLine.Services;
using HealthLine.Services.StaffServices;
using Microsoft.AspNetCore.Mvc;

namespace HealthLine.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StaffController : ControllerBase
    {
        private readonly StaffService staffService;

        public StaffController(StaffService staffService)
        {
            this.staffService = staffService;
        }

        [HttpPost("")]
        public async Task<IActionResult> CreateStaff([FromBody] CreateStaffDTO dto, CancellationToken ct)
        {
            var result = await staffService.CreateStaffAsync(dto, new ClaimsGetter(User), ct);

            if (!result.Success)
                return this.ToProblem(result);

            return Ok(result.Data);
        }

        [HttpGet("")]
        public async Task<IActionResult> GetStaffList(CancellationToken ct)
        {
            var result = await staffService.GetStaffListAsync(new ClaimsGetter(User), ct);

            if (!result.Success)
                return this.ToProblem(result);

            return Ok(result.Data);
        }

        [HttpGet("profile")]
        public async Task<IActionResult> GetMyStaffProfile(CancellationToken ct)
        {
            var result = await staffService.GetMyStaffAsync(new ClaimsGetter(User), ct);

            if (!result.Success)
                return this.ToProblem(result);

            return Ok(result.Data);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetStaff(long id, CancellationToken ct)
        {
            var result = await staffService.GetStaffAsync(id, new ClaimsGetter(User), ct);

            if (!result.Success)
                return this.ToProblem(result);

            return Ok(result.Data);
        }

        [HttpPatch("{id:int}")]
        public async Task<IActionResult> UpdateStaff(long id, [FromBody] UpdateStaffDTO dto, CancellationToken ct)
        {
            var result = await staffService.UpdateStaffAsync(id, dto, new ClaimsGetter(User), ct);

            if (!result.Success)
                return this.ToProblem(result);

            return Ok(result.Data);
        }

        [HttpPut("{id:int}/department")]
        public async Task<IActionResult> AssignDepartment(long id, [FromBody] AssignDepartmentDTO dto, CancellationToken ct)
        {
            var result = await staffService.AssignDepartmentAsync(id, dto, new ClaimsGetter(User), ct);

            if (!result.Success)
                return this.ToProblem(result);

            return Ok(result.Data);
        }

        [HttpPatch("{id:int}/deactivate")]
        public async Task<IActionResult> DeactivateStaff(long id, CancellationToken ct)
        {
            var result = await staffService.DeactivateStaffAsync(id, new ClaimsGetter(User), ct);

            if (!result.Success)
                return this.ToProblem(result);

            return Ok(result.Data);
        }

        [HttpPatch("{id:int}/reactivate")]
        public async Task<IActionResult> ReactivateStaff(long id, CancellationToken ct)
        {
            var result = await staffService.ReactivateStaffAsync(id, new ClaimsGetter(User), ct);

            if (!result.Success)
                return this.ToProblem(result);

            return Ok(result.Data);
        }
    }
}
