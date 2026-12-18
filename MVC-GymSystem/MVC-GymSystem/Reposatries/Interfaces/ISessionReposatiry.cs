using MVC_GymSystem.Entities;

namespace MVC_GymSystem.Reposatries.Interfaces
{
    public interface ISessionReposatiry : IGenericReposatiry<Session>
    {
        Task<IEnumerable<Session>> GetAllSessionsWithTrainerAsync(CancellationToken ct = default);
        Task<Session?> GetSessionWithTrainerByIdAsync(int id, CancellationToken ct = default);
    }
}
