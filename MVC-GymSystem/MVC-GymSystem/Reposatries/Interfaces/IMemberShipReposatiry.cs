using MVC_GymSystem.Entities;
using System.Linq.Expressions;

namespace MVC_GymSystem.Reposatries.Interfaces
{
    public interface IMemberShipReposatiry:IGenericReposatiry<Membership>
    {
        Task<List<Membership>> GetAllMembershipWithMembersAndPlansAsync(Expression<Func<Membership, bool>>? predicate = null, CancellationToken ct = default);
        Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct = default);
    }
}
