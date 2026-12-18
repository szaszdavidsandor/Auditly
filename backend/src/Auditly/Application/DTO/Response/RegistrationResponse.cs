namespace Application.DTO.Response
{
    public class RegistrationResponse
    {
        public UserResponse User { get; set; } = null!;
        public EntrepreneurResponse? Entrepreneur { get; set; }
        //public AccountantResponse? Accountant { get; set; }
    }
}
