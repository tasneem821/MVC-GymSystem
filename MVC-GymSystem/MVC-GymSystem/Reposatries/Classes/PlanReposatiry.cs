using Microsoft.EntityFrameworkCore;
using MVC_GymSystem.Contexts;
using MVC_GymSystem.Entities;
using MVC_GymSystem.Reposatries.Interfaces;

namespace MVC_GymSystem.Reposatries.Classes
{
    public class PlanReposatiry : IPlanReposatiry
    {
        private AppDBContext gymDbContext = new();

        public async Task<IEnumerable<Plans>> GetAllAsync(CancellationToken ct = default)
        {
            return await gymDbContext.Plans.AsNoTracking().ToListAsync();
        }

        public async Task<Plans?> GetPlanByIdAsync(int id, CancellationToken ct = default)
        {
            return await gymDbContext.Plans.FindAsync([id], cancellationToken: ct);
        }
    }
}
