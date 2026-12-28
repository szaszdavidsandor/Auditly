using Application.DTO.Request;
using Application.DTO.Response;
using Application.Interface;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class SpecializationController : ControllerBase
    {
        private readonly ISpecializationService _specializationService;

        public SpecializationController(ISpecializationService specializationService)
        {
            _specializationService = specializationService;
        }

        [HttpGet("GetAllSpecializations")]
        public async Task<ActionResult<IEnumerable<SpecializationResponse>>> GetAllSpecializations()
        {
            var specializations = await _specializationService.GetAllSpecializationsAsync();
            return Ok(specializations);
        }

        [HttpGet("GetSpecializationById/{id:int}")]
        public async Task<ActionResult<SpecializationResponse>> GetSpecializationById(int id)
        {
            var specialization = await _specializationService.GetSpecializationByIdAsync(id);

            return Ok(specialization);
        }

        [HttpPost("CreateSpecialization")]
        public async Task<ActionResult<SpecializationResponse?>> CreateSpecialization([FromBody] CreateSpecializationRequest requestDto)
        {
            var createdSpecialization = await _specializationService.CreateSpecializationAsync(requestDto);
            return StatusCode(StatusCodes.Status201Created, createdSpecialization);
        }

        [HttpPut("UpdateSpecialization/{id:int}")]
        public async Task<ActionResult<SpecializationResponse?>> UpdateSpecialization(int id, [FromBody] UpdateSpecializationRequest requestDto)
        {
            var specialization = await _specializationService.UpdateSpecializationAsync(id, requestDto);

            return Ok(specialization);
        }

        [HttpDelete("SoftDeleteSpecialization/{id:int}")]
        public async Task<IActionResult> SoftDeleteSpecialization(int id)
        {
            await _specializationService.SoftDeleteSpecializationAsync(id);

            return NoContent();
        }
    }
}
