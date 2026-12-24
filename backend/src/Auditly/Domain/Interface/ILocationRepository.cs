using Domain.Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.Interface
{
    public interface ILocationRepository
    {
        Task<IEnumerable<Location>> GetAllAsync();

        Task<Location?> GetByIdAsync(int id);

        Task<Location?> AddAsync(Location entity);

        Task<Location?> UpdateAsync(Location entity);

        Task<bool> SoftDeleteAsync(int id);
    }
}
