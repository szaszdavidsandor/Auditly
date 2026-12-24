using System.ComponentModel.DataAnnotations;

namespace Application.DTO.Request
{
    public class RegistrationRequest
    {
        [Required]
        public CreateUserRequest? User { get; set; }

        public int? LocationId { get; set; }

        public CreateEntrepreneurRequest? Entrepreneur { get; set; }
        public CreateAccountantRequest? Accountant { get; set; }
    }
}
