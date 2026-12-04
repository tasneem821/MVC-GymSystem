using Microsoft.AspNetCore.Mvc.Rendering;
using MVC_GymSystem.Reposatries.Classes;
using MVC_GymSystem.Reposatries.Interfaces;
using MVC_GymSystem.Services.Interfaces;
using MVC_GymSystem.ViewModels.Plans;

namespace MVC_GymSystem.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanReposatiry _planReposatiry;
        private readonly IMemberShipReposatiry _memberShipReposatiry;

        public PlanService(IPlanReposatiry planReposatiry,IMemberShipReposatiry memberShipReposatiry)
        {
            this._planReposatiry = planReposatiry;
            this._memberShipReposatiry = memberShipReposatiry;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _planReposatiry.GetAllAsync(ct:ct);
            return plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Description = p.Description,
                DurationDays = p.DurationDays,
                Price = p.Price,
                Name = p.Name
            });
        }

        public async Task<UpdateViewModel?> GetUpdatedPlansAsync(int planId, CancellationToken ct = default)
        {

            var plan = await _planReposatiry.GetPlanByIdAsync(planId, ct);
            if (plan is null || !plan.IsActive) return null;
            if (await HasCurrentMembershipAsync(planId, ct)) return null;
        


            return new UpdateViewModel()
            {
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price,
                PlanName = plan.Name
            };
            
        }

        public async Task<bool> ToggleActivationAsync(int planId, CancellationToken ct = default)
        {
            var plan = await _planReposatiry.GetPlanByIdAsync(planId, ct);
            if(plan is null ||(plan.IsActive && await HasCurrentMembershipAsync(planId,ct))) return false;
            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;
            return await _planReposatiry.UpdatedAsync(ct) > 0;

        }

        public  async Task<bool> UpdatePlanAsync(int id, UpdateViewModel updateView, CancellationToken ct = default)
        {
            var plan = await _planReposatiry.GetPlanByIdAsync(id, ct);
            if (plan is null || !plan.IsActive) return false;
            if (await HasCurrentMembershipAsync(id, ct)) return false;
            plan.Description = updateView.Description;
            plan.Price = updateView.Price;
            plan.DurationDays = updateView.DurationDays;
            plan.UpdatedAt = DateTime.Now;
            return await _planReposatiry.UpdatedAsync(ct) > 0;
        }

        #region Helper Methods:
        private async Task<bool> HasCurrentMembershipAsync(int planId,CancellationToken ct)
        {
            var now = DateTime.Now;
            return await _memberShipReposatiry.AnyAsync(m => m.PlanId == planId && m.EndDate >now, ct);

        }
        #endregion
    }
}
