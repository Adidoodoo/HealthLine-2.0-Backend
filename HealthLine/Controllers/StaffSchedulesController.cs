using HealthLine.DTOs.ScheduleDTOs;
using HealthLine.Services;
using HealthLine.Services.ScheduleServices;
using Microsoft.AspNetCore.Mvc;

namespace HealthLine.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StaffSchedulesController : ControllerBase
    {
        private readonly StaffScheduleService scheduleService;

        public StaffSchedulesController(StaffScheduleService scheduleService)
        {
            this.scheduleService = scheduleService;
        }

        [HttpGet("")]
        public async Task<IActionResult> GetMySchedules(CancellationToken ct)
        {
            var result = await scheduleService.GetMySchedulesAsync(new ClaimsGetter(User), ct);

            if (!result.Success)
                return this.ToProblem(result);

            return Ok(result.Data);
        }

        [HttpPost("")]
        public async Task<IActionResult> AddSchedule([FromBody] UpsertScheduleDTO dto, CancellationToken ct)
        {
            var result = await scheduleService.AddScheduleAsync(dto, new ClaimsGetter(User), ct);

            if (!result.Success)
                return this.ToProblem(result);

            return Ok(result.Data);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateSchedule(long id, [FromBody] UpsertScheduleDTO dto, CancellationToken ct)
        {
            var result = await scheduleService.UpdateScheduleAsync(id, dto, new ClaimsGetter(User), ct);

            if (!result.Success)
                return this.ToProblem(result);

            return Ok(result.Data);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteSchedule(long id, CancellationToken ct)
        {
            var result = await scheduleService.DeleteScheduleAsync(id, new ClaimsGetter(User), ct);

            if (!result.Success)
                return this.ToProblem(result);

            return NoContent();
        }
    }
}
