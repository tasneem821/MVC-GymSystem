using Microsoft.EntityFrameworkCore;
using MVC_GymSystem.Contexts;
using MVC_GymSystem.Entities;
using MVC_GymSystem.Reposatries.Interfaces;

namespace MVC_GymSystem.Reposatries.Classes
{
    public class TrainerReposatiry : GenericReposatiry<Trainer>,ITrainerReposatiry
    {
        public TrainerReposatiry(AppDBContext dBContext) : base(dBContext)
        {
        }

        public async Task<Trainer?> GetTrainerWithSessionsAsync(int id, CancellationToken ct = default)
            => await _dBContext.Trainers
                .AsNoTracking()
                .Include(t => t.Session)
                .FirstOrDefaultAsync(t => t.Id == id, ct);
    }
}

