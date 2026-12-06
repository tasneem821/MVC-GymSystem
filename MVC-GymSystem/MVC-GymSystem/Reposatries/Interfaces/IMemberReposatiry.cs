using MVC_GymSystem.Entities;
using System.Linq.Expressions;

namespace MVC_GymSystem.Reposatries.Interfaces
{
    public interface IMemberReposatiry
    {
        Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default);
        Task<Member?> GetMemberWithCurrentOrUpComingMemberShip(int id, DateTime now, CancellationToken ct = default);
  
    Task<int> AddAsync(Member entity,CancellationToken ct = default);
        Task<bool>AnyAsync(Expression<Func<Member,bool>>predicate,CancellationToken ct = default);
        Task<int>UpdateAsync(CancellationToken ct = default);
        Task<Member?> FirstOrDefaultAsync(Expression<Func<Member, bool>> predicate, bool tracking = false, CancellationToken ct = default);
    Task<int> DeleteAsync(Member entity,CancellationToken ct = default);
    
    }
}
