namespace Application.DTO.Response
{
    public class RegistrationResponse
    {
        public UserResponse User { get; set; } = null!;
        public LocationResponse? Location { get; set; }
        public TaxationFormatResponse? TaxationFormat { get; set; }
        public SpecializationResponse? Specialization { get; set; }
        public EntrepreneurResponse? Entrepreneur { get; set; }
        public AccountantResponse? Accountant { get; set; }
    }
}
