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
    }
}
