namespace Application.DTO.Response
{
    public class EntrepreneurResponse : ResponseBase
    {
        public int UserId { get; set; }

        public string CompanyName { get; set; } = string.Empty;

        public int? LocationId { get; set; }

        public int? TaxationFormatId { get; set; }
    }
}
