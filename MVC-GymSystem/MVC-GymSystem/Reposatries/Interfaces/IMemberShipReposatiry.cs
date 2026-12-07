using MVC_GymSystem.Entities;
using System.Linq.Expressions;

namespace MVC_GymSystem.Reposatries.Interfaces
{
    public interface IMemberShipReposatiry:IGenericReposatiry<Member>
    {
        Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct = default);
    }
}
