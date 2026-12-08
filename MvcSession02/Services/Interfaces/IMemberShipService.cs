using GymManagmentSystemG01.ViewModels.MemberShip;

namespace GymManagmentSystemG01.Services.Interfaces
{
    public interface IMemberShipService
    {
        Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipAsync(CancellationToken ct = default);

        Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default);
        Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default);
        Task<bool> CreateMembershipAsync(CreateMemberShipViewModel model, CancellationToken ct = default);
        Task<bool> CancelMemberShipAsync(int memberId, CancellationToken ct = default);
    }
}
