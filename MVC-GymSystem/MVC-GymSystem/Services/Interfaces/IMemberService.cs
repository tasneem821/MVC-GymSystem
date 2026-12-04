using MVC_GymSystem.ViewModels.Members;

namespace MVC_GymSystem.Services.Interfaces
{
    public interface IMemberService
    {
        public Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct);
    }
}
