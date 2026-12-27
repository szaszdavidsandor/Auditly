using System;

namespace Application.DTO.Response
{
    public class AccountantResponse: ResponseBase
    {
        public int UserId { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public string RegistrationNumber { get; set; } = string.Empty;
        public int? SpecializationId { get; set; }
    }
}
