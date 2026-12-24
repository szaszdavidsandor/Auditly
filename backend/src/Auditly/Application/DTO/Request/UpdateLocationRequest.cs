using System.ComponentModel.DataAnnotations;

namespace Application.DTO.Request
{
    public class UpdateLocationRequest
    {
        [MaxLength(100)]
        public string? City { get; set; }

        [MaxLength(20)]
        public string? ZipCode { get; set; }

        [MaxLength(100)]
        public string? Address { get; set; }
    }
}
