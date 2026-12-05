using GymManagmentSystem.Context;
using GymManagmentSystem.Entities;
using Microsoft.EntityFrameworkCore;
using MVC04.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC04.Repositories.Classes
{
    public class GenaricRepository<TEntity> : IGenaricRepository<TEntity> where TEntity : BaseEntity
    {
        protected readonly GymDBContext _dBContext;
        protected readonly DbSet<TEntity> _Set;
        public GenaricRepository(GymDBContext dBContext)
        {
            _dBContext = dBContext;
            _Set= dBContext.Set<TEntity>();
        }
        public async Task<int> AddAsync(TEntity Entity, CancellationToken ct = default)
        {
            _Set.Add(Entity);
            return await SaveAsync(ct);

        }

        public Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
        {
            return _Set.AnyAsync(predicate, ct);
        }

        public async Task<int> DeleteAsync(TEntity Entity, CancellationToken ct = default)
        {
            _Set.Remove(Entity);
            return await SaveAsync(ct);
        }

        public async Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> Predicate, bool Tracking = false, CancellationToken ct = default)
        {
            IQueryable<TEntity> query = Tracking ? _Set : _Set.AsNoTracking();
            return await query.FirstOrDefaultAsync(Predicate, ct);
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
        {
            IQueryable<TEntity> query = _Set.AsNoTracking();
            return await query.ToListAsync(ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
           return await SaveAsync(ct);
        }
        private async Task<int> SaveAsync(CancellationToken ct)
        {
            try
            {
                return await _dBContext.SaveChangesAsync(ct);

            }
            catch (DbUpdateConcurrencyException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}
