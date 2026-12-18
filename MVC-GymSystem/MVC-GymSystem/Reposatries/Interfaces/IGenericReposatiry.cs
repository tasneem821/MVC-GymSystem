using MVC_GymSystem.Entities;
using System.Linq.Expressions;

namespace MVC_GymSystem.Reposatries.Interfaces
{
    public interface IGenericReposatiry<TEntity> where TEntity : BaseEntity
    {
        Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default);

        Task<bool> AnyAsync(Expression <Func<TEntity,bool>>predicate,CancellationToken ct = default);
        Task<int> AddAsync(TEntity entity,CancellationToken ct = default);

        Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate,bool tracking = false, CancellationToken ct = default);

        Task<int> UpdateAsync(CancellationToken ct = default);

        Task<int> DeleteAsync(TEntity entity,CancellationToken ct = default);
        Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default);

        Task<int> CountAsync(Expression<Func<TEntity,bool>>? expression = default,CancellationToken ct = default);

    }
}
