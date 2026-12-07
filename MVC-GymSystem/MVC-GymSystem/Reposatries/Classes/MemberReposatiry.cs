using Microsoft.EntityFrameworkCore;
using MVC_GymSystem.Contexts;
using MVC_GymSystem.Entities;
using MVC_GymSystem.Reposatries.Interfaces;
using System.Linq.Expressions;

namespace MVC_GymSystem.Reposatries.Classes
{
    public class MemberReposatiry :GenericReposatiry<Member>, IMemberReposatiry
    {
        private readonly AppDBContext _dBContext;

        public MemberReposatiry(AppDBContext dBContext):base(dBContext)
        {
            _dBContext = dBContext;
        }



        public async Task<Member?> GetMemberWithCurrentOrUpComingMemberShip(int id, DateTime now, CancellationToken ct = default)
            => await _dBContext.Members.AsNoTracking()
            .Include(m => m.MemberSubscription
            .Where(mp => mp.EndDate > now)
            .OrderBy(mp => mp.StartDate)
            .Take(1))
            .ThenInclude(mp => mp.Plan)
            .FirstOrDefaultAsync(m => m.Id == id, ct);


    }
}
