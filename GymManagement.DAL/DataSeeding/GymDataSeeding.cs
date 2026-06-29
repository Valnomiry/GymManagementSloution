using GymManagement.DbContexts;
using GymManagement.Models;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace GymManagement.DAL.DataSeeding
{
    public static class GymDataSeeding
    {
        public static async Task SeedDataAsync(GymDbContext context, string seedFolderPath,ILogger logger, CancellationToken ct)
        {

            try
            {
                if (!context.Plans.Any())
                {

                    var plans = LoadDataFromJsonFile<Plan>(seedFolderPath, "plans.json");

                    //add the plans to the context

                    if (plans.Any())
                    {
                        await context.Plans.AddRangeAsync(plans);
                        await context.SaveChangesAsync(ct);
                                            }

                }
            }
            catch (Exception ex)
            {

                logger.LogError(ex, "An error occurred while seeding the database."+ ex.Message);
            }
        }

        public static List<T> LoadDataFromJsonFile<T>(string seedFolderPath, string fileName)
        {
            var filePath = Path.Combine(seedFolderPath, fileName);
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Seed data file not found");

            var jsonData = File.ReadAllText(filePath);
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            var result = JsonSerializer.Deserialize<List<T>>(jsonData, options) ?? [];
            return result;
        }

    }
}
