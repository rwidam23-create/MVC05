using MVC04.ViewModel.Members;
using MVC04.ViewModel.Plan;

namespace MVC04.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>>GetAllMemberAsync(CancellationToken ct = default);
        Task<MemberDetailsViewModel> GetMemberDetailsAsync(int MemberId, CancellationToken ct=default);
        Task<bool> CreateMemberAsync(CreateMemberViewModel model,CancellationToken ct= default);
        Task<UpdateMemberViewModel> GetMemberToUpdateAsync(int MemberId, CancellationToken ct=default);
        Task<bool> UpdateMemberDetailsAsync(int id, UpdateMemberViewModel model, CancellationToken ct=default);
        Task<bool> RemoveMemberAsync(int MemberId, CancellationToken ct = default);
    }
}
