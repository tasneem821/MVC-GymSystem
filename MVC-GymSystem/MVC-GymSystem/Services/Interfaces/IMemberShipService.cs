using MVC_GymSystem.Entities;
using MVC_GymSystem.ViewModels.MemberShip;
using System.Linq.Expressions;

namespace MVC_GymSystem.Services.Interfaces
{
    public interface IMemberShipService
    {
        Task<IEnumerable<MemberShipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default);
        Task<IEnumerable<PlanSelectListViewModel>> GetPlanSelectListViewsAsync(CancellationToken ct = default);

        Task<IEnumerable<MemberSelectListViewModel>> GetMemberSelectListViewsAsync(CancellationToken ct = default);
Task<bool> CreateMembershipAsync(CreateMemberShipViewModel model,CancellationToken ct = default);
        Task<bool> CancelMemberShipAsync(int membershipId , CancellationToken ct = default);

    }
}
