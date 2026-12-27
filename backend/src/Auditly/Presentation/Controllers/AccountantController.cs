using Application.DTO.Request;
using Application.DTO.Response;
using Application.Interface;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AccountantController : ControllerBase
    {
        private readonly IAccountantService _accountantService;

        public AccountantController(IAccountantService accountantService)
        {
            _accountantService = accountantService;
        }

        [HttpGet("GetAllAccountants")]
        public async Task<ActionResult<IEnumerable<AccountantResponse>>> GetAllAccountants()
        {
            var accountants = await _accountantService.GetAllAccountantsAsync();
            return Ok(accountants);
        }

        [HttpGet("GetAccountantById/{id:int}")]
        public async Task<ActionResult<AccountantResponse>> GetAccountantById(int id)
        {
            var accountant = await _accountantService.GetAccountantByIdAsync(id);

            return Ok(accountant);
        }

        [HttpPost("CreateAccountant")]
        public async Task<ActionResult<AccountantResponse?>> CreateAccountant([FromBody] CreateAccountantRequest requestDto)
        {
            var createdAccountant = await _accountantService.CreateAccountantAsync(requestDto);
            return StatusCode(StatusCodes.Status201Created, createdAccountant);
        }

        [HttpPut("UpdateAccountant/{id:int}")]
        public async Task<ActionResult<AccountantResponse?>> UpdateAccountant(int id, [FromBody] UpdateAccountantRequest requestDto)
        {
            var accountant = await _accountantService.UpdateAccountantAsync(id, requestDto);

            return Ok(accountant);
        }

        [HttpDelete("SoftDeleteAccountant/{id:int}")]
        public async Task<IActionResult> SoftDeleteAccountant(int id)
        {
            await _accountantService.SoftDeleteAccountantAsync(id);

            return NoContent();
        }
    }
}
