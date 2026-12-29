using System.ComponentModel.DataAnnotations;

namespace Application.DTO.Request
{
    public class UpdateTaxationFormatRequest
    {
        [MaxLength(200)]
        public string? Name { get; set; }

        [MaxLength(200)]
        public string? Description { get; set; }
    }
}
