using GymManagmentSystemG01.ViewModels.Members;

namespace GymManagmentSystemG01.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default);
        Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct = default);
        Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default);
        Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int memberid, CancellationToken ct = default);
        Task<bool> UpdateMemberDetailsAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default);
        Task<bool> RemoveMemberAsync(int memberid, CancellationToken ct = default);
        Task<String?> GetMemberPhotoAsync(int memberId, CancellationToken ct = default);
    }
}
