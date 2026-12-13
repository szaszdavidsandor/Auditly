using Application.DTO.Request;
using Application.DTO.Response;
using Application.Interface;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class EntrepreneurController : ControllerBase
    {
        private readonly IEntrepreneurService _entrepreneurService;

        public EntrepreneurController(IEntrepreneurService entrepreneurService)
        {
            _entrepreneurService = entrepreneurService;
        }

        [HttpGet("GetAllEntrepreneurs")]
        public async Task<ActionResult<IEnumerable<EntrepreneurResponse>>> GetAllEntrepreneurs()
        {
            var entrepreneurs = await _entrepreneurService.GetAllEntrepreneursAsync();
            return Ok(entrepreneurs);
        }

        [HttpGet("GetEntrepreneurById/{id:int}")]
        public async Task<ActionResult<EntrepreneurResponse>> GetEntrepreneurById(int id)
        {
            var entrepreneur = await _entrepreneurService.GetEntrepreneurByIdAsync(id);

            return Ok(entrepreneur);
        }

        [HttpPost("CreateEntrepreneur")]
        public async Task<ActionResult<EntrepreneurResponse?>> CreateEntrepreneur([FromBody] CreateEntrepreneurRequest requestDto)
        {
            var createdEntrepreneur = await _entrepreneurService.CreateEntrepreneurAsync(requestDto);
            return StatusCode(StatusCodes.Status201Created, createdEntrepreneur);
        }

        [HttpPut("UpdateEntrepreneur/{id:int}")]
        public async Task<ActionResult<EntrepreneurResponse?>> UpdateEntrepreneur(int id, [FromBody] UpdateEntrepreneurRequest requestDto)
        {
            var entrepreneur = await _entrepreneurService.UpdateEntrepreneurAsync(id, requestDto);

            return Ok(entrepreneur);
        }

        [HttpDelete("SoftDeleteEntrepreneur/{id:int}")]
        public async Task<IActionResult> SoftDeleteEntrepreneur(int id)
        {
            await _entrepreneurService.SoftDeleteEntrepreneurAsync(id);

            return NoContent();
        }
    }
}
