using MVC_GymSystem.Entities;
using System.Linq.Expressions;

namespace MVC_GymSystem.Reposatries.Interfaces
{
    public interface IMemberReposatiry:IGenericReposatiry<Member>
    {
    
        Task<Member?> GetMemberWithCurrentOrUpComingMemberShip(int id, DateTime now, CancellationToken ct = default);
  
   
    
    }
}
