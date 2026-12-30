using System.ComponentModel.DataAnnotations;
using Domain.Enum;

namespace Application.DTO.Request
{
    public class VerifyTokenRequest
    {
        [Required]
        public string Token { get; set; } = string.Empty;

        [Required]
        public TokenType Type { get; set; }
    }
}
