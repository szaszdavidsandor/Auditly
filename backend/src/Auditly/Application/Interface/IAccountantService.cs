using Application.DTO.Request;
using Application.DTO.Response;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Interface
{
    public interface IAccountantService
    {
        Task<IEnumerable<AccountantResponse?>> GetAllAccountantsAsync();
        Task<AccountantResponse?> GetAccountantByIdAsync(int id);
        Task<AccountantResponse?> CreateAccountantAsync(CreateAccountantRequest requestDto);
        Task<AccountantResponse?> UpdateAccountantAsync(int id, UpdateAccountantRequest requestDto);
        Task<bool> SoftDeleteAccountantAsync(int id);
    }
}
