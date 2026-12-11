using Domain.Enum;

namespace Application.DTO.Response
{
    public class EntrepreneurResponse
    {
        public int Id { get; set; }
        public int UserId { get; set; }

        public string? FullName { get; set; } = string.Empty;
        public string? Email { get; set; } = string.Empty;

        public string CompanyName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;

        public int? LocationId { get; set; }
        public int? SpecializationId { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
