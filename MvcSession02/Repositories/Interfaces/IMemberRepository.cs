using GymManagmentSystemG01.Entities;
using System.Linq.Expressions;

namespace GymManagmentSystemG01.Repositories.Interfaces
{
    public interface IMemberRepository:IGenericRepository<Member>
    {   
        Task<Member?> GetMemberWithCurrentOrUpcomingMemberShipAsync(int memberId, DateTime now, CancellationToken ct = default);

        Task<String?> GetPhotoAsync(int memberId, CancellationToken ct = default);
    }
}
