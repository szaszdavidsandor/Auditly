using Application.DTO.Request;
using Application.DTO.Response;
using Application.Interface;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class LocationController : ControllerBase
    {
        private readonly ILocationService _locationService;

        public LocationController(ILocationService locationService)
        {
            _locationService = locationService;
        }

        [HttpGet("GetAllLocations")]
        public async Task<ActionResult<IEnumerable<LocationResponse>>> GetAllLocations()
        {
            var locations = await _locationService.GetAllLocationsAsync();
            return Ok(locations);
        }

        [HttpGet("GetLocationById/{id:int}")]
        public async Task<ActionResult<LocationResponse>> GetLocationById(int id)
        {
            var location = await _locationService.GetLocationByIdAsync(id);

            return Ok(location);
        }

        [HttpPost("CreateLocation")]
        public async Task<ActionResult<LocationResponse?>> CreateLocation([FromBody] CreateLocationRequest requestDto)
        {
            var createdLocation = await _locationService.CreateLocationAsync(requestDto);
            return StatusCode(StatusCodes.Status201Created, createdLocation);
        }

        [HttpPut("UpdateLocation/{id:int}")]
        public async Task<ActionResult<LocationResponse?>> UpdateLocation(int id, [FromBody] UpdateLocationRequest requestDto)
        {
            var location = await _locationService.UpdateLocationAsync(id, requestDto);

            return Ok(location);
        }

        [HttpDelete("SoftDeleteLocation/{id:int}")]
        public async Task<IActionResult> SoftDeleteLocation(int id)
        {
            await _locationService.SoftDeleteLocationAsync(id);

            return NoContent();
        }
    }
}
