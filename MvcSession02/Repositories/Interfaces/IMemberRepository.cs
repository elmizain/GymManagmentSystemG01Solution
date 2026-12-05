using GymManagmentSystemG01.Entities;
sing System.Linq.Expressions;

namespace GymManagmentSystemG01.Repositories.Interfaces
{
    public interface IMemberRepository:IGenericRepository<Member>
    {   
        Task<Member?> GetMemberWithCurrentOrUpcomingMemberShipAsync(int memberId, DateTime now, CancellationToken ct = default);


    }
}
