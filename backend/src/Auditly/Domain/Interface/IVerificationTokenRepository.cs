using Domain.Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain.Interface
{
    public interface IVerificationTokenRepository
    {
        Task<VerificationToken?> GetByIdAsync(int id);

        Task<VerificationToken?> GetByTokenAsync(string token);

        Task<IEnumerable<VerificationToken>> GetByUserIdAsync(int userId);

        Task<VerificationToken?> AddAsync(VerificationToken entity);

        Task<VerificationToken?> UpdateAsync(VerificationToken entity);

        Task<bool> DeleteAsync(int id);
    }
}
