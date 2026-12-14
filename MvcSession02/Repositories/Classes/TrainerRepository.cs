using GymManagmentSystemG01.Entities;
using GymManagmentSystemG01.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagmentSystemG01.Repositories.Classes
{
    public class TrainerRepository : ITrainerRepository
    {
        private readonly GymDbContext _dbcontext;
        
        public TrainerRepository(GymDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }
       public async Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct = default)
        => await _dbcontext.Trainers.AsNoTracking().ToListAsync(CancellationToken: ct);


       public async Task<bool> AnyAsync(Expression<Func<Trainer, bool>> predicate, CancellationToken ct = default)
          => _dbcontext.Trainers.AsNoTracking().AnyAsync(predicate, ct);

       public async Task<Trainer?> FristOrDefaultAsync(Expression<Func<Trainer, bool>> predicate, bool tracking = false, CancellationToken ct = default)
       {
            IQueryable<Trainer> query = tracking ? _dbcontext.Trainers : _dbcontext.Trainers.AsNoTracking();
            return await query.FirstOrDefaultAsync(predicate, ct);
       }
        
       public async Task<int> AddAsync(Trainer entity, CancellationToken ct = default)
       {
            _dbcontext.Trainers.Add(entity);
            return await SaveAsync(ct);
       }
       public async Task<int> UpdateAsync(CancellationToken ct = default)
       {
            return await SaveAsync(ct);
       }

        private async Task<int> SaveAsync(CancellationToken ct)
        {
            try
            {
                return await _dbcontext.SaveChangesAsync(ct);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                // Handle concurrency exception
                throw new Exception("A concurrency error occurred while saving changes.", ex);
            }
            catch (DbUpdateException ex)
            {
                // Handle database update exception
                throw new Exception("An error occurred while updating the database.", ex);
            }
            catch (Exception ex)
            {
                // Handle other exceptions
                throw new Exception("An unexpected error occurred while saving changes.", ex);
            }
        }

        public async Task<int> DeleteAsync(Trainer entity, CancellationToken ct = default)
        {
            _dbcontext.Trainers.Remove(entity);
             return await SaveAsync(ct);
        }
    }
      
    
}
