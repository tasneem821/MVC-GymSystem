using Microsoft.EntityFrameworkCore;
using MVC_GymSystem.Contexts;
using MVC_GymSystem.Entities;
using MVC_GymSystem.Reposatries.Interfaces;
using System.Linq.Expressions;
namespace MVC_GymSystem.Reposatries.Classes
{
    public class GenericReposatiry<TEntity> : IGenericReposatiry<TEntity> where TEntity : BaseEntity
    {
        protected readonly AppDBContext _dBContext;
        protected readonly DbSet<TEntity> _Set;

        public GenericReposatiry(AppDBContext dBContext)
        {
            _dBContext = dBContext;
            _Set = _dBContext.Set<TEntity>();
        }

        public async Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
        {
            _Set.Add(entity);
            return await SaveAsync(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
=> await _Set.AnyAsync(predicate, ct);

        public async Task<int> CountAsync(Expression<Func<TEntity, bool>>? expression = null, CancellationToken ct = default)
=> expression is null ? await _Set.CountAsync(ct) : await _Set.CountAsync(expression, ct);

        public async Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default)
        {
            _Set.Remove(entity);
            return await SaveAsync(ct);
        }

        public async Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, bool tracking = false, CancellationToken ct = default)
        {
            IQueryable<TEntity> query = tracking ? _Set : _Set.AsNoTracking();
            return await query.FirstOrDefaultAsync(predicate, ct);
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
        {
            IQueryable<TEntity> query = _Set.AsNoTracking();
            return await query.ToListAsync(ct);
        }



        public async Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default)
=> await _Set.FindAsync([id], ct).AsTask();

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await _dBContext.SaveChangesAsync(ct);
        }


        #region Helper Methods:
        private async Task<int> SaveAsync(CancellationToken ct)
        {

            return await _dBContext.SaveChangesAsync(ct);

        }
        #endregion
    }
}
