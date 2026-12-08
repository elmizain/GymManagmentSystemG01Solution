using GymManagmentSystemG01.Entities;
using System.Linq.Expressions;

namespace GymManagmentSystemG01.Repositories.Interfaces
{
    public interface IMemberShipRepository: IGenericRepository<MemberShip>
    {
        Task<List<MemberShip>> GetMemberShipsWithMemberAndPlanAsync(Expression<Func<MemberShip, bool>>? predicate = null,CancellationToken ct = default);
        Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct = default);
    }
}
