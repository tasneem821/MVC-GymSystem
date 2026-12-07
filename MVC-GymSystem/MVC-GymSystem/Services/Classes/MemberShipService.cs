using AutoMapper;
using MVC_GymSystem.Entities;
using MVC_GymSystem.Reposatries.Classes;
using MVC_GymSystem.Reposatries.Interfaces;
using MVC_GymSystem.Services.Interfaces;
using MVC_GymSystem.ViewModels.MemberShip;

namespace MVC_GymSystem.Services.Classes
{
    public class MemberShipService : IMemberShipService
    {
        private readonly IMemberShipReposatiry _membershipReposatiry;
        private readonly IMapper _mapper;
        private readonly IPlanReposatiry planReposatiry;
        private readonly IMemberReposatiry memberReposatiry;

        public MemberShipService(IMemberShipReposatiry membershipReposatiry,IMapper mapper,IPlanReposatiry planReposatiry,IMemberReposatiry memberReposatiry)
        {
           _membershipReposatiry = membershipReposatiry;
            _mapper = mapper;
            this.planReposatiry = planReposatiry;
            this.memberReposatiry = memberReposatiry;
        }

        public async Task<bool> CancelMemberShipAsync(int membershipId, CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var membership = await _membershipReposatiry.FirstOrDefaultAsync(m=>m.MemberId == membershipId&&m.EndDate>now,tracking:true,ct);
            if (membership is null) return false;
            int affected;
            if (membership.StartDate > now)
            {
                affected = await _membershipReposatiry.DeleteAsync(membership,ct);
            }
            else
            {
                membership.EndDate = now;
                membership.StartDate = now;
                affected =await  _membershipReposatiry.UpdateAsync(ct);
            }

            return affected > 0;
        }

        public async Task<bool> CreateMembershipAsync(CreateMemberShipViewModel model, CancellationToken ct = default)
        {
            if (!await memberReposatiry.AnyAsync(m => m.Id == model.MemberId, ct)) return false;
            var plan = await planReposatiry.GetPlanByIdAsync(model.PlanId, ct);
            if (plan is null || !plan.IsActive) return false;
            var now = DateTime.Now;
            var startDate = model.StartDate ?? now;
            if (startDate.Date > now.Date) return false;
            var latestEndDate = await _membershipReposatiry.GetLatestEndDateAsync(model.MemberId, now,ct);
            if (latestEndDate.HasValue && startDate < latestEndDate.Value) startDate = latestEndDate.Value;

            var entity = new Membership
            {
                MemberId = model.MemberId,
                PlanId = plan.Id,
                CreatedAt = now,
                StartDate = startDate,
                EndDate = startDate.AddDays(plan.DurationDays)
            };
            return await _membershipReposatiry.AddAsync(entity, ct)>0;
        }

        public async Task<IEnumerable<MemberShipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var membership = await _membershipReposatiry.GetAllMembershipWithMembersAndPlansAsync(ct: ct);
            return _mapper.Map<IEnumerable<MemberShipViewModel>>(membership);
        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetMemberSelectListViewsAsync(CancellationToken ct = default)
        {
            var members = await memberReposatiry.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetPlanSelectListViewsAsync(CancellationToken ct = default)
        {
            var plans = await planReposatiry.GetAllAsync(p => p.IsActive, ct);
            return _mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);
        }
    }
}
