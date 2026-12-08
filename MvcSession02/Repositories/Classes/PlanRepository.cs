using GymManagmentSystemG01.Contexts;
using GymManagmentSystemG01.Entities;
using GymManagmentSystemG01.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagmentSystemG01.Repositories.Classes
{
    public class PlanRepository: IPlanRepository
    {
        private GymDbContext _dbContext;// I/O

        public PlanRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<Plan>> GetAll(Expression<Func<Plan, bool>>? predicate = null,  CancellationToken ct = default)
        {
            IQueryable<Plan> query = _dbContext.Plans;

            if (predicate != null) query = query.Where(predicate);

            return await query.ToListAsync(ct);
        }

        public async Task<Plan?> GetPlanById(int id, CancellationToken ct = default)
        {
            return await _dbContext.Plans.FindAsync([id], ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}
