using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MVC_GymSystem.Contexts;
using MVC_GymSystem.DataSeeding;
using MVC_GymSystem.Entities.Identity;

namespace MVC_GymSystem
{
    public static class ProgramExtension
    {
        public static async Task MigrateAndSeedAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var services = scope.ServiceProvider;

            var dbContext = services.GetRequiredService<AppDBContext>();
            var logger = services.GetRequiredService<ILogger<Program>>();

            var pending = (await dbContext.Database.GetPendingMigrationsAsync()).ToList();
            if (pending.Count > 0)
            {
                logger.LogInformation("Applying {Count} pending migrations...", pending.Count);
                await dbContext.Database.MigrateAsync();
            }

            await GymDataSeeding.SeedAsync(dbContext, logger);

            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

            await IdentityDataSeeding.SeedIdentityAsync(roleManager, userManager, logger);
        }
    }
}
