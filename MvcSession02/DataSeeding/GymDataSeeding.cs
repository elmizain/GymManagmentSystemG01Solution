using GymManagmentSystemG01.Contexts;
using GymManagmentSystemG01.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
usind.System.Text.Json.Serialization;

namespace GymManagmentSystemG01.DataSeeding
{
    public static class GymDataSeeding
    {
        public static async Task SeedAsync(GymDbContext dbContext,String SeedFilePath,ILogger logger,CancellationToken ct = default)
        {
            try
            {
                if(!await dbContext.Plans.AnyAsync(ct))
                {
                    var plans = LoadDataFriomJsonFile<Plan>("Plans.json", SeedFilePath);

                    if(plans.Count > 0)
                    {
                        dbContext.Plans.AddRange(plans);
                        logger.LogInformation("Seeded {Count} plans.", plans.Count);
                    }
                }

                if (dbContext.ChangeTracker.HasChanges)
                    await dbContext.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Gym data Seeding failed.");
                throw;
            }
        }
      
        private static List<T> LoadDataFriomJsonFile<T>(string fileName, string FolderName)
        {
            var filePath = Path.Combine(FolderName, fileName); //File/Plans.Json

            if(!File.Exists(filePath))
            
                throw new FileNotFoundException($"Seed data file not found: {fileName}");

            var data = File.ReadAllText(filePath);//Read file data string

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            options.Converters.Add(new JsonStringEnumConverter());

            return JsonSerializer.Deserialize<List<T>>(data, options) ?? [];
            
        }
    }
}
