using Domain.Enum;

namespace Application.DTO.Response
{
    public class VerificationTokenResponse
    {
        public int Id { get; set; }
        public string Token { get; set; } = string.Empty;
        public TokenType Type { get; set; }
        public DateTime ExpiresAt { get; set; }
        public bool IsExpired { get; set; }
        public bool IsUsed { get; set; }
        public int UserId { get; set; }
    }
}
