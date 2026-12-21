using HealthLine.DTOs.PatientDTOs;
using HealthLine.Services;
using HealthLine.Services.PatientServices;
using Microsoft.AspNetCore.Mvc;

namespace HealthLine.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PatientController : ControllerBase
    {
        private readonly PatientProfileService patientProfileService;
        private readonly WalkInPatientService walkInPatientService;

        public PatientController(PatientProfileService patientProfileService, WalkInPatientService walkInPatientService)
        {
            this.patientProfileService = patientProfileService;
            this.walkInPatientService = walkInPatientService;
        }

        [HttpPost("")]
        public async Task<IActionResult> CreatePatientProfile([FromBody] CreatePatientProfileDTO dto, CancellationToken ct)
        {
            var result = await patientProfileService.CreateMyPatientProfileAsync(dto, new ClaimsGetter(User), ct);

            if (!result.Success)
                return this.ToProblem(result);

            return Ok(result.Data);
        }

        [HttpGet("profile")]
        public async Task<IActionResult> GetMyPatientProfile(CancellationToken ct)
        {
            var result = await patientProfileService.GetMyPatientProfileAsync(new ClaimsGetter(User), ct);

            if (!result.Success)
                return this.ToProblem(result);

            return Ok(result.Data);
        }

        [HttpPatch("profile")]
        public async Task<IActionResult> UpdateMyPatientProfile([FromBody] UpdatePatientProfileDTO dto, CancellationToken ct)
        {
            var result = await patientProfileService.UpdateMyPatientProfileAsync(dto, new ClaimsGetter(User), ct);

            if (!result.Success)
                return this.ToProblem(result);

            return Ok(result.Data);
        }

        [HttpPost("walk-in")]
        public async Task<IActionResult> CreateWalkIn([FromBody] CreateWalkInPatientDTO dto, CancellationToken ct)
        {
            var result = await walkInPatientService.CreateWalkInAsync(dto, new ClaimsGetter(User), ct);

            if (!result.Success)
                return this.ToProblem(result);

            return Ok(result.Data);
        }

        [HttpGet("walk-in")]
        public async Task<IActionResult> GetWalkIns([FromQuery] string? search, CancellationToken ct)
        {
            var result = await walkInPatientService.GetWalkInsAsync(search, new ClaimsGetter(User), ct);

            if (!result.Success)
                return this.ToProblem(result);

            return Ok(result.Data);
        }

        [HttpGet("walk-in/{id:int}")]
        public async Task<IActionResult> GetWalkIn(long id, CancellationToken ct)
        {
            var result = await walkInPatientService.GetWalkInAsync(id, new ClaimsGetter(User), ct);

            if (!result.Success)
                return this.ToProblem(result);

            return Ok(result.Data);
        }

        [HttpPatch("walk-in/{id:int}")]
        public async Task<IActionResult> UpdateWalkIn(long id, [FromBody] UpdateWalkInPatientDTO dto, CancellationToken ct)
        {
            var result = await walkInPatientService.UpdateWalkInAsync(id, dto, new ClaimsGetter(User), ct);

            if (!result.Success)
                return this.ToProblem(result);

            return Ok(result.Data);
        }
    }
}
