using GymManagementSystem.DAL.Data.Context;
using GymManagementSystem.DAL.Models;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace GymManagementSystem.DAL.DataSeed
{
    public static class PlanDataSeeding
    {
        public static async Task SeedAsync(GymDbContext dbcontext,string SeedFolderPath,ILogger logger)
        {
            try
            {
                if (!dbcontext.Plans.Any())
                {
                    var plans = LoadDataFromJsonFile<Plan>(SeedFolderPath, "plans.json");
                    if (plans.Any())
                    {
                        dbcontext.Plans.AddRange(plans);
                        logger.LogInformation($"Plans Seeded With Count {plans.Count}");
                    }

                    if (dbcontext.ChangeTracker.HasChanges())
                        await dbcontext.SaveChangesAsync();
                    else
                        logger.LogInformation("Plans Seeded Already");
                }
            }
            catch (Exception ex)
            {
                logger.LogError("Plan Data Seed Failed");
                throw;
            }
        }
        private static List<T> LoadDataFromJsonFile<T>(string FolderPath,string FilaName)
        {
            var filePath = Path.Combine(FolderPath, FilaName);

            if (!File.Exists(filePath))
                throw new FileNotFoundException($"File Path not found{filePath}");

            var data = File.ReadAllText(filePath);

            // Deserialize -> From JSON string to C# objects (List<T>)
            var returnedData = JsonSerializer.Deserialize<List<T>>(data, new JsonSerializerOptions() {
                PropertyNameCaseInsensitive = true
            });
            return returnedData ?? []; 

        }
    }
}
