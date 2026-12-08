using GymManagmentSystemG01.Contexts;
using GymManagmentSystemG01.Entities;
using GymManagmentSystemG01.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagmentSystemG01.Repositories.Classes
{
    public class MemberShipRepository:GenericRepository<MemberShip>, IMemberShipRepository
    {
        private readonly GymDbContext _dbContext;
        public MemberShipRepository(GymDbContext dbContext):base(dbContext)
        {
            _dbContext = dbContext;
        }

       

        public async Task<List<MemberShip>> GetMemberShipsWithMemberAndPlanAsync(Expression<Func<MemberShip, bool>>? predicate = null, CancellationToken ct = default)
        {
            IQueryable<MemberShip> query = _dbContext.MemberShips.AsNoTracking().Include(M => M.plan).Include(M => M.Member);

            if (Predicate is not null) query = query.Where(predicate);

            return await query.OrderBy(m => m.StartDate).ToListAsync(ct);
        }

        public async Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
            return await _dbContext.Memberships.Where(m => m.MemberId == memberId && m.EndDate > now).MaxAsync(m => (DateTime?)m.EndDate, ct);
        }
    }
}
