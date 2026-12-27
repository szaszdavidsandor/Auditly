using Domain.Enum;

namespace Application.DTO.Response
{
    public class UserResponse : ResponseBase
    {
        public string? FullName { get; set; } = string.Empty;
        public string? Email { get; set; } = string.Empty;
        public string? Phone { get; set; } = string.Empty;
        public Role Role { get; set; }
    }
}
