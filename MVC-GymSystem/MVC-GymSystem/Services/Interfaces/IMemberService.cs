using MVC_GymSystem.ViewModels.Members;

namespace MVC_GymSystem.Services.Interfaces
{
    public interface IMemberService
    {
        public Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);
        public Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberId,CancellationToken ct = default);
        public Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default);
        public Task<UpdateMemberViewModel?> GetMemberToUpdate (int memberId,CancellationToken ct = default);
        public Task<bool> UpdateMemberAsync(int memberId,UpdateMemberViewModel model, CancellationToken ct = default);

        public Task<bool> RemoveMemberAsync(int memberId,CancellationToken ct = default);
    }
}
