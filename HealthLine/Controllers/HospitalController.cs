using HealthLine.DTOs.HospitalDTOs;
using HealthLine.Services;
using HealthLine.Services.HospitalServices;
using Microsoft.AspNetCore.Mvc;

namespace HealthLine.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HospitalController : ControllerBase
    {
        private readonly HospitalService hospitalService;

        public HospitalController(HospitalService hospitalService)
        {
            this.hospitalService = hospitalService;
        }

        [HttpGet("profile")]
        public async Task<IActionResult> GetHospitalProfile(CancellationToken ct)
        {
            var result = await hospitalService.GetHospitalProfileAsync(new ClaimsGetter(User), ct);

            if (!result.Success)
                return this.ToProblem(result);

            return Ok(result.Data);
        }

        [HttpPatch("profile")]
        public async Task<IActionResult> UpdateHospitalInfo([FromBody] UpdateHospitalDTO dto, CancellationToken ct)
        {
            var result = await hospitalService.UpdateHospitalInfoAsync(dto, new ClaimsGetter(User), ct);

            if (!result.Success)
                return this.ToProblem(result);

            return Ok(result.Data);
        }
    }
}
