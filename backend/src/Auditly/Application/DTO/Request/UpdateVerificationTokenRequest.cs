using Domain.Enum;

namespace Application.DTO.Request
{
    public class UpdateVerificationTokenRequest
    {
        public TokenType? Type { get; set; }

        public bool? IsUsed { get; set; }
    }
}
