using System.ComponentModel.DataAnnotations;

namespace Application.DTO.Request
{
    public class CreateLocationRequest
    {
        [Required]
        [MaxLength(100)]
        public string City { get; set; }

        [Required]
        [MaxLength(20)]
        public string ZipCode { get; set; }

        [Required]
        [MaxLength(100)]
        public string Address { get; set; }
    }
}