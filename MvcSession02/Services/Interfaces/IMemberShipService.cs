using GymManagmentSystemG01.ViewModels.MemberShip;

namespace GymManagmentSystemG01.Services.Interfaces
{
    public interface IMemberShipService
    {
        Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipAsync(CancellationToken ct = default);
    }
}
