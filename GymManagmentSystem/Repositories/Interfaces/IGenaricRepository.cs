using GymManagmentSystem.Entities;
using System.Linq.Expressions;
using System.Security.Principal;

namespace MVC04.Repositories.Interfaces
{
    public interface IGenaricRepository<TEntity> where TEntity:BaseEntity
    {
        Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default);
        Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> Predicate, bool Tracking = false, CancellationToken ct = default);
        Task<int> AddAsync(TEntity Entity, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
        Task<int> DeleteAsync(TEntity Entity, CancellationToken ct = default);
    }
}
