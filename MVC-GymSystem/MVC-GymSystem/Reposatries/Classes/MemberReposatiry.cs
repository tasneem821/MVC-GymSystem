using Microsoft.EntityFrameworkCore;
using MVC_GymSystem.Contexts;
using MVC_GymSystem.Entities;
using MVC_GymSystem.Reposatries.Interfaces;

namespace MVC_GymSystem.Reposatries.Classes
{
    public class MemberReposatiry : IMemberReposatiry
    {
        private readonly AppDBContext _dBContext;

        public MemberReposatiry(AppDBContext dBContext)
        {
            _dBContext = dBContext;
        }
        public async Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default)
        {
           return await -_dBContext.Members.AsNoTracking().ToListAsync(cancellationToken:ct);
        }
    }
}
