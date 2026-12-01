using System.Data;
using System.Linq.Expressions;

namespace GymManagmentSystemG01.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);
        Task<Member?> FristOrDefaultAsync(Expression<Func<Member, bool>> predicate, bool tracking = false, CancellationToken ct = default);
        Task<Member?> GetMemberWithCurrentOrUpcomingMemberShipAsync(int memberId, DateTime now, CancellationToken ct = default);
    }
}
