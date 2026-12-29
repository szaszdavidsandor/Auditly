using Domain.Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.Interface
{
    public interface ITaxationFormatRepository
    {
        Task<IEnumerable<TaxationFormat>> GetAllAsync();

        Task<TaxationFormat?> GetByIdAsync(int id);

        Task<TaxationFormat?> GetByNameAsync(string name);

        Task<TaxationFormat?> AddAsync(TaxationFormat entity);

        Task<TaxationFormat?> UpdateAsync(TaxationFormat entity);

        Task<bool> SoftDeleteAsync(int id);
    }
}
