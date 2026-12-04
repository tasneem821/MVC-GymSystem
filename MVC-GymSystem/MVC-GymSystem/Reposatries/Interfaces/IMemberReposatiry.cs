using MVC_GymSystem.Entities;

namespace MVC_GymSystem.Reposatries.Interfaces
{
    public interface IMemberReposatiry
    {
        Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default);
    }
}
