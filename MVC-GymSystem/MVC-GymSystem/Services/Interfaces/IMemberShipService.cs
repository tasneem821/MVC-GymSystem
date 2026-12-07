using MVC_GymSystem.Entities;
using MVC_GymSystem.ViewModels.MemberShip;
using System.Linq.Expressions;

namespace MVC_GymSystem.Services.Interfaces
{
    public interface IMemberShipService
    {
        Task<IEnumerable<MemberShipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default);

    
    }
}
