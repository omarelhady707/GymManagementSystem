using GymManagementSystem.DAL.Models;
using GymManagementSystem.DAL.SeedingClasses;
using GymManagementSystem.Dbcontexts;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.PL
{
    public static class ProgramExtentions
    {
        public static async Task SeedAndMigrateAsync(this WebApplication app,CancellationToken ct= default)
        {
            var scope = app.Services.CreateScope();
            var dbcontext = scope.ServiceProvider.GetRequiredService<AppDbcontext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            var role = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var user = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var rootpath = app.Environment.ContentRootPath;
            var seedpath = Path.Combine(rootpath, "wwwroot", "Files");
            var pending = await dbcontext.Database.GetPendingMigrationsAsync(ct);
            if(pending.Any())
            {
                logger.LogInformation($"pending {pending.Count()} Migrations ");
                await dbcontext.Database.MigrateAsync(ct);
            }

            var res = await GymDataSeeding.seedingData(dbcontext, logger, seedpath);
            await IdentityDataSeeding.IdentitySeedingData(user, role, logger, ct);

            if (!res)
            {
                throw new Exception("Seeding Data failed");
            }

        }
    }
}
