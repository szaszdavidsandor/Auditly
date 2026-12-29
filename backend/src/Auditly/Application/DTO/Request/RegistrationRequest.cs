using System.ComponentModel.DataAnnotations;

namespace Application.DTO.Request
{
    public class RegistrationRequest
    {
        [Required]
        public CreateUserRequest User { get; set; }

        public CreateLocationRequest? Location { get; set; }

        public CreateTaxationFormatRequest? TaxationFormat { get; set; }

        public CreateSpecializationRequest? Specialization { get; set; }

        public CreateEntrepreneurRequest? Entrepreneur { get; set; }
        public CreateAccountantRequest? Accountant { get; set; }
    }
}
