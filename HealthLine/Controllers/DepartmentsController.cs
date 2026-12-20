using HealthLine.DTOs.DepartmentDTOs;
using HealthLine.Services;
using HealthLine.Services.DepartmentServices;
using Microsoft.AspNetCore.Mvc;

namespace HealthLine.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DepartmentsController : ControllerBase
    {
        private readonly DepartmentService departmentService;

        public DepartmentsController(DepartmentService departmentService)
        {
            this.departmentService = departmentService;
        }

        [HttpGet("")]
        public async Task<IActionResult> GetDepartments(CancellationToken ct)
        {
            var result = await departmentService.GetDepartmentsAsync(new ClaimsGetter(User), ct);

            if (!result.Success)
                return this.ToProblem(result);

            return Ok(result.Data);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetDepartment(long id, CancellationToken ct)
        {
            var result = await departmentService.GetDepartmentAsync(id, new ClaimsGetter(User), ct);

            if (!result.Success)
                return this.ToProblem(result);

            return Ok(result.Data);
        }

        [HttpPost("")]
        public async Task<IActionResult> CreateDepartment([FromBody] CreateDepartmentDTO dto, CancellationToken ct)
        {
            var result = await departmentService.CreateDepartmentAsync(dto, new ClaimsGetter(User), ct);

            if (!result.Success)
                return this.ToProblem(result);

            return Ok(result.Data);
        }

        [HttpPatch("{id:int}")]
        public async Task<IActionResult> UpdateDepartment(long id, [FromBody] UpdateDepartmentDTO dto, CancellationToken ct)
        {
            var result = await departmentService.UpdateDepartmentAsync(id, dto, new ClaimsGetter(User), ct);

            if (!result.Success)
                return this.ToProblem(result);

            return Ok(result.Data);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteDepartment(long id, CancellationToken ct)
        {
            var result = await departmentService.DeleteDepartmentAsync(id, new ClaimsGetter(User), ct);

            if (!result.Success)
                return this.ToProblem(result);

            return NoContent();
        }
    }
}
