using MVC_GymSystem.Entities;

namespace MVC_GymSystem.Reposatries.Interfaces
{
    public interface ITrainerReposatiry : IGenericReposatiry<Trainer>
    {
        Task<Trainer?> GetTrainerWithSessionsAsync(int id, CancellationToken ct = default);
    }
}
