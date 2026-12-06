using Microsoft.EntityFrameworkCore;
using MVC_GymSystem.Contexts;
using MVC_GymSystem.Entities;
using MVC_GymSystem.Reposatries.Interfaces;
using System.Linq.Expressions;

namespace MVC_GymSystem.Reposatries.Classes
{
    public class MemberReposatiry : IMemberReposatiry
    {
        private readonly AppDBContext _dBContext;

        public MemberReposatiry(AppDBContext dBContext)
        {
            _dBContext = dBContext;
        }

        public async Task<int> AddAsync(Member entity, CancellationToken ct = default)
        {
            _dBContext.Members.Add(entity);
            return await SaveAsync(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<Member,bool>> predicate, CancellationToken ct = default)
=> await _dBContext.Members.AsNoTracking().AnyAsync(predicate,ct);

        public async Task<int> DeleteAsync(Member entity, CancellationToken ct = default)
        {
            _dBContext.Members.Remove(entity);
            return await SaveAsync(ct);
        }

        public async Task<Member?> FirstOrDefaultAsync(Expression<Func<Member, bool>> predicate, bool tracking = false, CancellationToken ct = default)
        {
            IQueryable<Member> query = tracking ? _dBContext.Members : _dBContext.Members.AsNoTracking();
            return await query.FirstOrDefaultAsync(predicate, ct);
        }

        public async Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default)
        {
           return await _dBContext.Members.AsNoTracking().ToListAsync(cancellationToken:ct);
        }

        public async Task<Member?> GetMemberWithCurrentOrUpComingMemberShip(int id, DateTime now, CancellationToken ct = default)
            => await _dBContext.Members.AsNoTracking()
            .Include(m => m.MemberSubscription
            .Where(mp => mp.EndDate > now)
            .OrderBy(mp => mp.StartDate)
            .Take(1))
            .ThenInclude(mp => mp.Plan)
            .FirstOrDefaultAsync(m => m.Id == id, ct);

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await _dBContext.SaveChangesAsync(ct);
        }


        #region Helper Methods:
        private async Task<int> SaveAsync(CancellationToken ct)
        {

                return await _dBContext.SaveChangesAsync(ct);

        }
        #endregion
    }
}
