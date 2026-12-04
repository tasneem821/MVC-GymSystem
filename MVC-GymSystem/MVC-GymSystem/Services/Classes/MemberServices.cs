using MVC_GymSystem.Reposatries.Classes;
using MVC_GymSystem.Reposatries.Interfaces;
using MVC_GymSystem.Services.Interfaces;
using MVC_GymSystem.ViewModels.Members;

namespace MVC_GymSystem.Services.Classes
{
    public class MemberServices : IMemberService
    {
        private readonly IMemberReposatiry _memberReposatiry;

        public MemberServices(IMemberReposatiry memberReposatiry)
        {
            _memberReposatiry = memberReposatiry;
        }
        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct)
        {
            var members = await _memberReposatiry.GetAllMembersAsync(ct);
            //Mapping
        }
    }
}
