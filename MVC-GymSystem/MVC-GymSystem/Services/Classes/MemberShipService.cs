using AutoMapper;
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

        public MemberShipService(IMemberShipReposatiry membershipReposatiry,IMapper mapper)
        {
           _membershipReposatiry = membershipReposatiry;
            _mapper = mapper;
        }
        public async Task<IEnumerable<MemberShipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var membership = await _membershipReposatiry.GetAllMembershipWithMembersAndPlansAsync(ct: ct);
            return _mapper.Map<IEnumerable<MemberShipViewModel>>(membership);
        }
    }
}
