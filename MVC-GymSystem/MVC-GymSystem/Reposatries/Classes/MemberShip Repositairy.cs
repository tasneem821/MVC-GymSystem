using Microsoft.EntityFrameworkCore;
using MVC_GymSystem.Contexts;
using MVC_GymSystem.Entities;
using MVC_GymSystem.Reposatries.Interfaces;
using System.Linq.Expressions;

namespace MVC_GymSystem.Reposatries.Classes
{
    public class MemberShip_Repositairy : IMemberShipReposatiry
    {
        private readonly AppDBContext dBContext;

        public MemberShip_Repositairy(AppDBContext dBContext)
        {
            this.dBContext = dBContext;
        }
        public async Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct = default)
        {
            return await dBContext.Memberships.AnyAsync(predicate, ct);
        }
    }
}
