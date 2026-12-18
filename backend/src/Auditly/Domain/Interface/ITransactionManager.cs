using System.Threading.Tasks;

namespace Domain.Interface
{
    public interface ITransactionManager
    {
        Task BeginAsync();
        Task CommitAsync();
        Task RollbackAsync();
    }
}
