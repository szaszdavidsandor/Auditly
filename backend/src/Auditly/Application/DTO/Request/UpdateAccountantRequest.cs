using System.ComponentModel.DataAnnotations;

namespace Application.DTO.Request
{
    public class UpdateAccountantRequest
    {
        [MaxLength(200)]
        public string? CompanyName { get; set; }

        [MaxLength(14)]
        public string? RegistrationNumber { get; set; }
    }
}
