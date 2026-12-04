using MVC_GymSystem.ViewModels.Plans;

namespace MVC_GymSystem.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);
        Task<UpdateViewModel?> GetUpdatedPlansAsync(int planId,CancellationToken ct = default);
        Task<bool>UpdatePlanAsync ( int id, UpdateViewModel updateView, CancellationToken ct = default);
        Task<bool> ToggleActivationAsync(int planId,CancellationToken ct = default);

    }
}
