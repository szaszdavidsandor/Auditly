using Domain.Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.Interface
{
    public interface ISpecializationRepository
    {
        Task<IEnumerable<Specialization>> GetAllAsync();

        Task<Specialization?> GetByIdAsync(int id);

        Task<Specialization?> GetByNameAsync(string name);

        Task<Specialization?> AddAsync(Specialization entity);

        Task<Specialization?> UpdateAsync(Specialization entity);

        Task<bool> SoftDeleteAsync(int id);
    }
}
