using Domain.Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.Interface
{
    public interface IEntrepreneurRepository
    {
        Task<IEnumerable<Entrepreneur>> GetAllAsync();

        Task<Entrepreneur?> GetByIdAsync(int id);

        Task<Entrepreneur?> GetByTaxNumberAsync(string taxNumber);

        Task<Entrepreneur?> GetByCompanyNameAsync(string companyName);

        Task<Entrepreneur?> AddAsync(Entrepreneur entity);

        Task<Entrepreneur?> UpdateAsync(Entrepreneur entity);

        Task<bool> SoftDeleteAsync(int id);
    }
}
