using Microsoft.EntityFrameworkCore;
using MVC_GymSystem.Contexts;
using MVC_GymSystem.Entities;
using MVC_GymSystem.Reposatries.Interfaces;

namespace MVC_GymSystem.Reposatries.Classes
{
    public class SessionReposatiry:GenericReposatiry<Session>,ISessionReposatiry
    {
        public SessionReposatiry(AppDBContext dBContext) : base(dBContext)
        {
        }

        public async Task<IEnumerable<Session>> GetAllSessionsWithTrainerAsync(CancellationToken ct = default)
            => await _dBContext.Session
                .AsNoTracking()
                .Include(s => s.Trainer)
                .OrderBy(s => s.StartDate)
                .ToListAsync(ct);

        public async Task<Session?> GetSessionWithTrainerByIdAsync(int id, CancellationToken ct = default)
            => await _dBContext.Session
                .AsNoTracking()
                .Include(s => s.Trainer)
                .FirstOrDefaultAsync(s => s.Id == id, ct);
    }
}
