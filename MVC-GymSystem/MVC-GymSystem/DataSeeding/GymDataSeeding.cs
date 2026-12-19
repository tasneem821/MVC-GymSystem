using Microsoft.EntityFrameworkCore;
using MVC_GymSystem.Contexts;
using MVC_GymSystem.Entities;

namespace MVC_GymSystem.DataSeeding
{
    public class GymDataSeeding
    {
        public static async Task SeedAsync(AppDBContext dbContext, ILogger logger)
        {
            try
            {
                if (!await dbContext.Plans.AnyAsync())
                {
                    var now = DateTime.Now;
                    var plans = new List<Plans>
                    {
                        new Plans
                        {
                            Name = "Monthly Basic",
                            Description = "Access to gym floor and cardio equipment for 30 days.",
                            DurationDays = 30,
                            Price = 650m,
                            IsActive = true,
                            CreatedAt = now,
                            UpdatedAt = now
                        },
                        new Plans
                        {
                            Name = "Quarterly Standard",
                            Description = "Gym floor access plus group sessions for 90 days.",
                            DurationDays = 90,
                            Price = 1750m,
                            IsActive = true,
                            CreatedAt = now,
                            UpdatedAt = now
                        },
                        new Plans
                        {
                            Name = "Annual Pro",
                            Description = "Full-year membership with priority booking and coaching perks.",
                            DurationDays = 365,
                            Price = 5800m,
                            IsActive = true,
                            CreatedAt = now,
                            UpdatedAt = now
                        }
                    };

                    await dbContext.Plans.AddRangeAsync(plans);
                    await dbContext.SaveChangesAsync();
                    logger.LogInformation("Gym plans seeded successfully.");
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while seeding gym data.");
            }
        }
    }
}
