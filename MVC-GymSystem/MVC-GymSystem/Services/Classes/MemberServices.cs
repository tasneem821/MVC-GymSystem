using AutoMapper;
using MVC_GymSystem.Entities;
using MVC_GymSystem.Reposatries.Classes;
using MVC_GymSystem.Reposatries.Interfaces;
using MVC_GymSystem.Services.Interfaces;
using MVC_GymSystem.ViewModels.Members;

namespace MVC_GymSystem.Services.Classes
{
    public class MemberServices : IMemberService
    {
        private readonly IMemberReposatiry _memberReposatiry;
        private readonly IMapper mapper;

        public MemberServices(IMemberReposatiry memberReposatiry , IMapper mapper)
        {
            _memberReposatiry = memberReposatiry;
            this.mapper = mapper;
        }
        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct)
        {
            var members = await _memberReposatiry.GetAllMembersAsync(ct);
            //Mapping
            return mapper.Map<IEnumerable<Member>,IEnumerable<MemberViewModel>>(members);
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;
            var memberDetails = await _memberReposatiry.GetMemberWithCurrentOrUpComingMemberShip(memberId, now,ct);
            if (memberDetails is null) return null;
            var viewModel =  mapper.Map<Member,MemberDetailsViewModel>(memberDetails);
            var memberShip = memberDetails.MemberSubscription.FirstOrDefault();
            if(memberShip is not null)
            {
                viewModel.MemberShipStatus = memberShip.StartDate <= now ? "Active" : "UpComing";
            }
            return viewModel;
        }
    }
}
