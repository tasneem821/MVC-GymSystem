using Microsoft.EntityFrameworkCore;
using MVC_GymSystem.Contexts;
using MVC_GymSystem.Entities;
using MVC_GymSystem.Reposatries.Interfaces;
using System.Linq.Expressions;

namespace MVC_GymSystem.Reposatries.Classes
{
    public class PlanReposatiry : IPlanReposatiry
    {
        private readonly AppDBContext _dBContext;

        public PlanReposatiry(AppDBContext dBContext)
        {
            this._dBContext = dBContext;
        }
        public async Task<IEnumerable<Plans>> GetAllAsync(Expression<Func<Plans, bool>>? predicate = null,CancellationToken ct = default)
        {
            return await _dBContext.Plans.AsNoTracking().ToListAsync();
        }

        public async Task<Plans?> GetPlanByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dBContext.Plans.FindAsync([id], cancellationToken: ct);
        }

        public async Task<int> UpdatedAsync(CancellationToken ct = default)
        {
            try
            {
                return await _dBContext.SaveChangesAsync(ct);
            }
            catch(DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}
