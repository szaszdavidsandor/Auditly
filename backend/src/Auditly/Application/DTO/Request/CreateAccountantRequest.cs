using System.ComponentModel.DataAnnotations;

namespace Application.DTO.Request
{
    public class CreateAccountantRequest
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        [MaxLength(200)]
        public string CompanyName { get; set; }

        [Required]
        [MaxLength(14)]
        public string RegistrationNumber { get; set; }

        public int? SpecializationId { get; set; }
    }
}
