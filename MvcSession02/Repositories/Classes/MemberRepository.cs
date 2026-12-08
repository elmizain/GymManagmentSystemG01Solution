using GymManagmentSystemG01.Contexts;
using GymManagmentSystemG01.Entities;
using GymManagmentSystemG01.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagmentSystemG01.Repositories.Classes
{
    public class MemberRepository:GenericRepository<Member>, IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext):base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Member?> IMemberRepository.GetMemberWithCurrentOrUpcomingMemberShipAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking().Include(m => m.MemberScriptions.Where(mp=>mp.EndDate > now).OrderBy(mp => mp.StartDate).Take(1)).ThenInclude(mp => mp.plan).FristOrDefaultAsync(m => m.Id == memberId, ct);
        }

        public Task<string?> GetPhotoAsync(int memberId, CancellationToken ct = default)
        {
           return _Set.AsNoTracking().Where(m => m.Id == memberId).Select(m => m.photo).FirstOrDefaultAsync(ct);
        }
    }
}
