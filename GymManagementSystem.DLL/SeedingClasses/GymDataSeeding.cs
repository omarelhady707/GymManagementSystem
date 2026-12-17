using GymManagementSystem.Dbcontexts;
using GymManagementSystem.Models;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GymManagementSystem.DAL.SeedingClasses
{
    public static class GymDataSeeding
    {
        public static async Task<bool> seedingData(AppDbcontext dbcontext, ILogger logger, string pathfile,CancellationToken ct =default)
        {
            if (!dbcontext.Plans.Any())
            {
                var plans = LoadData<Plan>("plan.txt",pathfile);
                if (plans.Count == 0)
                    return false ;
                await dbcontext.AddRangeAsync(plans, ct);
                logger.LogInformation($"seeded {plans.Count} plans");
            }
            if (dbcontext.ChangeTracker.HasChanges())
            {
                await dbcontext.SaveChangesAsync(ct);
            }
            return true;
        }
        private static List<T> LoadData<T>(string filename,string rootfile){
            var pathfile = Path.Combine(rootfile, filename);
            if (!File.Exists(pathfile))
                throw new FileNotFoundException($"file not found in a path  {pathfile}");

            var data = File.ReadAllText(pathfile);
            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };
            options.Converters.Add(new  JsonStringEnumConverter());
            return  JsonSerializer.Deserialize<List<T>>(data) ?? [];
        }
    }
}
