using System.ComponentModel.DataAnnotations;
using Domain.Enum;

namespace Application.DTO.Request
{
    public class CreateVerificationTokenRequest
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        public TokenType Type { get; set; }
    }
}
