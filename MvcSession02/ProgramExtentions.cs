using GymManagmentSystemG01.Contexts;
using GymManagmentSystemG01.DataSeeding;
using GymManagmentSystemG01.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystemG01
{
    public static class ProgramExtentions
    {
        public static async Task MigrateAndSeedAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();

            var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();

            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

            var pending = (await dbContext.Databace.GetPendingMigrationsAsync()).ToList();

            if(pending.Count > 0)
            {
                logger.LogInformation("Applying {Count} pending migrations...", pending.Count);
                await dbContext.Database.MigrateAsync();
            }

            var seedpath = Path.Combine(app.Environment.ContentRootpath, "wwwroot", "Files");
            await GymDataSeeding.SeedAsync(dbContext, seedpath, logger);

            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManger<IdentityRole>>();
            var UserManager = scope.ServiceProvider.GetRequiredService<UserManger<ApplicatinUser>>();

            await IdentityDataSeeding.SeedIdentityAsync(roleManager, UserManager, logger);
        }
    }
}
