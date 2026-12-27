using Domain.Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.Interface
{
    public interface IAccountantRepository
    {
        Task<IEnumerable<Accountant>> GetAllAsync();

        Task<Accountant?> GetByIdAsync(int id);

        Task<Accountant?> GetByRegistrationNumberAsync(string registrationNumber);

        Task<Accountant?> GetByCompanyNameAsync(string companyName);

        Task<Accountant?> AddAsync(Accountant entity);

        Task<Accountant?> UpdateAsync(Accountant entity);

        Task<bool> SoftDeleteAsync(int id);
    }
}
