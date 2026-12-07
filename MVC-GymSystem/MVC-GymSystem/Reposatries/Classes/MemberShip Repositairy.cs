using Microsoft.EntityFrameworkCore;
using MVC_GymSystem.Contexts;
using MVC_GymSystem.Entities;
using MVC_GymSystem.Reposatries.Interfaces;
using System.Linq.Expressions;

namespace MVC_GymSystem.Reposatries.Classes
{
    public class MemberShip_Repositairy : GenericReposatiry<Membership>,IMemberShipReposatiry
    {
        private readonly AppDBContext _dBContext;

        public MemberShip_Repositairy(AppDBContext dBContext):base(dBContext)
        {
            _dBContext = dBContext;
        }

        public async Task<List<Membership>> GetAllMembershipWithMembersAndPlansAsync(Expression<Func<Membership, bool>>? predicate = null, CancellationToken ct = default)
        {
            IQueryable<Membership> query = _dBContext.Memberships.AsNoTracking()
                .Include(m => m.Plan)
                .Include(m => m.Member);
            if(predicate is not null)  query = query.Where(predicate);
            return await query.OrderBy(m => m.StartDate).ToListAsync(ct);

        }

        public async Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
            return await _dBContext.Memberships
                            .Where(m => m.MemberId == memberId && m.EndDate > now)
                            .MaxAsync(m => (DateTime?)m.EndDate, ct);
                }
    }
}
