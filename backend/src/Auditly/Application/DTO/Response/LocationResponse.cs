namespace Application.DTO.Response
{
    public class LocationResponse : ResponseBase
    {
        public string City { get; set; } = string.Empty;
        public string ZipCode { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
    }
}
