using Microsoft.AspNetCore.Identity;
using MVC_GymSystem.Entities.Identity;

namespace MVC_GymSystem.DataSeeding
{
    public static class IdentityDataSeeding
    {
        public static async Task SeedIdentityAsync(RoleManager<IdentityRole>roleManager,
            UserManager<ApplicationUser>userManager,ILogger logger)
        {
            if (!roleManager.Roles.Any())
            {
                await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                await roleManager.CreateAsync(new IdentityRole("Admin"));

            }
            if (!userManager.Users.Any())
            {
                var superAdmin = new ApplicationUser
                {
                    FirstName = "Gym",
                    LastName = "Admin",
                    UserName = "GymAdmin",
                    Email = "Admin@gmail.com",
                    PhoneNumber = "01123456780"
                };
                var admin = new ApplicationUser
                {
                    FirstName = "Front",
                    LastName = "Desk",
                    UserName = "FrontDesk",
                    Email = "Desk@gmail.com",
                    PhoneNumber = "01223456780"
                };
                //assign user to roles
                var result = await userManager.CreateAsync(superAdmin, "P@ssw0rd");
                if (result.Succeeded) await userManager.AddToRoleAsync(superAdmin, "SuperAdmin");

                 result = await userManager.CreateAsync(admin, "P@ssw0rd");
                if (result.Succeeded) await userManager.AddToRoleAsync(admin, "Admin");
                logger.LogInformation("User Seeding Identity Successed");
            }
        }
    }
}
