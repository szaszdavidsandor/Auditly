using System;

namespace Application.DTO.Response
{
    public class SpecializationResponse : ResponseBase
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
