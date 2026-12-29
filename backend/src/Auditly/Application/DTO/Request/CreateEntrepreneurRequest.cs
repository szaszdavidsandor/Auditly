using System.ComponentModel.DataAnnotations;

namespace Application.DTO.Request
{
    public class CreateEntrepreneurRequest
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        [MaxLength(100)]
        public string CompanyName { get; set; }

        [Required]
        [MaxLength(13)]
        public string TaxNumber { get; set; }

        public int? LocationId { get; set; }

        public int? TaxationFormatId { get; set; }
    }
}