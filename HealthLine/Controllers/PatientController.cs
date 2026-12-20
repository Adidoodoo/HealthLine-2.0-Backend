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

        public PatientController(PatientProfileService patientProfileService)
        {
            this.patientProfileService = patientProfileService;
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
    }
}
