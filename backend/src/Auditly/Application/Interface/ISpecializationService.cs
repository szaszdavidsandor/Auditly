using Application.DTO.Request;
using Application.DTO.Response;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Interface
{
    public interface ISpecializationService
    {
        Task<IEnumerable<SpecializationResponse?>> GetAllSpecializationsAsync();
        Task<SpecializationResponse?> GetSpecializationByIdAsync(int id);
        Task<SpecializationResponse?> CreateSpecializationAsync(CreateSpecializationRequest requestDto);
        Task<SpecializationResponse?> UpdateSpecializationAsync(int id, UpdateSpecializationRequest requestDto);
        Task<bool> SoftDeleteSpecializationAsync(int id);
    }
}
