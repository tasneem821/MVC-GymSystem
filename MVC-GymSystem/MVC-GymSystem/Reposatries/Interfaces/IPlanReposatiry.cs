using MVC_GymSystem.Entities;
using System.Linq.Expressions;

namespace MVC_GymSystem.Reposatries.Interfaces
{
    public interface IPlanReposatiry
    {
        Task<IEnumerable<Plans>> GetAllAsync(Expression<Func<Plans, bool>>? predicate = null,CancellationToken ct =  default);
        Task<Plans?> GetPlanByIdAsync(int id, CancellationToken ct = default);
        Task<int> UpdatedAsync(CancellationToken ct = default);
    }
}
