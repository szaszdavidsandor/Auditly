using Application.DTO.Request;
using Application.DTO.Response;
using Application.Interface;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TaxationFormatController : ControllerBase
    {
        private readonly ITaxationFormatService _taxationFormatService;

        public TaxationFormatController(ITaxationFormatService taxationFormatService)
        {
            _taxationFormatService = taxationFormatService;
        }

        [HttpGet("GetAllTaxationFormats")]
        public async Task<ActionResult<IEnumerable<TaxationFormatResponse>>> GetAllTaxationFormats()
        {
            var taxationFormats = await _taxationFormatService.GetAllTaxationFormatsAsync();
            return Ok(taxationFormats);
        }

        [HttpGet("GetTaxationFormatById/{id:int}")]
        public async Task<ActionResult<TaxationFormatResponse>> GetTaxationFormatById(int id)
        {
            var taxationFormat = await _taxationFormatService.GetTaxationFormatByIdAsync(id);

            return Ok(taxationFormat);
        }

        [HttpPost("CreateTaxationFormat")]
        public async Task<ActionResult<TaxationFormatResponse?>> CreateTaxationFormat([FromBody] CreateTaxationFormatRequest requestDto)
        {
            var createdTaxationFormat = await _taxationFormatService.CreateTaxationFormatAsync(requestDto);
            return StatusCode(StatusCodes.Status201Created, createdTaxationFormat);
        }

        [HttpPut("UpdateTaxationFormat/{id:int}")]
        public async Task<ActionResult<TaxationFormatResponse?>> UpdateTaxationFormat(int id, [FromBody] UpdateTaxationFormatRequest requestDto)
        {
            var taxationFormat = await _taxationFormatService.UpdateTaxationFormatAsync(id, requestDto);

            return Ok(taxationFormat);
        }

        [HttpDelete("SoftDeleteTaxationFormat/{id:int}")]
        public async Task<IActionResult> SoftDeleteTaxationFormat(int id)
        {
            await _taxationFormatService.SoftDeleteTaxationFormatAsync(id);

            return NoContent();
        }
    }
}
