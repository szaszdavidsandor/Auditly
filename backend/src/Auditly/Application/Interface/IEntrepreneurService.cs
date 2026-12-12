using Application.DTO.Request;
using Application.DTO.Response;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Interface
{
    public interface IEntrepreneurService
    {
        Task<IEnumerable<EntrepreneurResponse?>> GetAllEntrepreneursAsync();
        Task<EntrepreneurResponse?> GetEntrepreneurByIdAsync(int id);
        Task<EntrepreneurResponse?> CreateEntrepreneurAsync(CreateEntrepreneurRequest requestDto);
        Task<EntrepreneurResponse?> UpdateEntrepreneurAsync(int id, UpdateEntrepreneurRequest requestDto);
        Task<bool> SoftDeleteEntrepreneurAsync(int id);
    }
}
