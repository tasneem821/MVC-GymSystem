using MVC_GymSystem.Entities;

namespace MVC_GymSystem.Reposatries.Interfaces
{
    public interface IPlanReposatiry
    {
        Task<IEnumerable<Plans>> GetAllAsync(CancellationToken ct =  default);
        Task<Plans?> GetPlanByIdAsync(int id, CancellationToken ct = default);
        Task<int> UpdatedAsync(CancellationToken ct = default);
    }
}
