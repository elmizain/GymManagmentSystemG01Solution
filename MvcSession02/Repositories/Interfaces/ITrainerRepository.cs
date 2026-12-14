using GymManagmentSystemG01.Entities;
using Microsoft.EntityFrameworkCore.Internal;
using System.Linq.Expressions;

namespace GymManagmentSystemG01.Repositories.Interfaces
{
    public class ITrainerRepository
    {
        Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<Trainer, bool>> predicate, CancellationToken ct = default);
        Task<Trainer?> FristOrDefaultAsync(Expression<Func<Trainer, bool>> predicate, bool tracking = false, CancellationToken ct = default);
        Task<int> AddAsync(Trainer entity, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
        Task<int> DeleteAsync(Trainer entity, CancellationToken ct = default);

    }
}
