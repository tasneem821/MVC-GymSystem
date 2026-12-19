using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MVC_GymSystem.Contexts;
using MVC_GymSystem.Entities.Identity;
using MVC_GymSystem.MailHelpers;
using MVC_GymSystem.Profiles;
using MVC_GymSystem.Reposatries.Classes;
using MVC_GymSystem.Reposatries.Interfaces;
using MVC_GymSystem.Services.Classes;
using MVC_GymSystem.Services.Interfaces;

namespace MVC_GymSystem
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            #region Services:
            builder.Services.Configure<MailSettings>(builder.Configuration.GetSection("MailSettings"));
            builder.Services.AddDbContext<AppDBContext>(options =>
            {
                //options.UseSqlServer(builder.Configuration.GetSection("ConnectionStrings")["DefaultConnection"]);
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });
            builder.Services.AddScoped<IPlanReposatiry, PlanReposatiry>();
            builder.Services.AddScoped<IMemberShipReposatiry, MemberShip_Repositairy>();
            builder.Services.AddScoped<IPlanService, PlanService>();
            builder.Services.AddScoped<IMemberReposatiry, MemberReposatiry>();
            builder.Services.AddScoped<IMemberService, MemberServices>();
            builder.Services.AddScoped<IMemberShipService, MemberShipService>();
            builder.Services.AddScoped<ITrainerReposatiry, TrainerReposatiry>();
            builder.Services.AddScoped<ITrainerServices, TrainerServices>();
            builder.Services.AddScoped<ISessionReposatiry, SessionReposatiry>();
            builder.Services.AddScoped<ISessionService, SessionServices>();
            builder.Services.AddScoped<IAnalyticsServices, AnalyticsServices>();
            builder.Services.AddScoped<IMailServices,MailServices>();
            builder.Services.AddScoped(typeof(IGenericReposatiry<>), typeof(GenericReposatiry<>));
            builder.Services.AddAutoMapper(config =>
            {
                config.AddProfile(new MappingProfile());
            });

            #endregion


            #region Identity:
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(Options =>
            {
                Options.User.RequireUniqueEmail = true;
                Options.Password.RequiredLength = 6;
                Options.Lockout.MaxFailedAccessAttempts = 5;
                Options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);

            })
                .AddEntityFrameworkStores<AppDBContext>()
                .AddDefaultTokenProviders();
            #endregion
            var app = builder.Build();
            await app.MigrateAndSeedAsync();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Account}/{action=Login}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
