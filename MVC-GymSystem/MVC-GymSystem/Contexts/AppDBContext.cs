using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MVC_GymSystem.Entities;
using MVC_GymSystem.Entities.Identity;
using System.Reflection;
namespace MVC_GymSystem.Contexts
{
    public class AppDBContext:IdentityDbContext<ApplicationUser>
    {
        public AppDBContext(DbContextOptions<AppDBContext> options):base(options)
        {

        }

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlServer("Server=.;DataBase=GymDatabase;Trusted_Connection=true;TrustServerCertificate=true");  
        //        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            base.OnModelCreating(modelBuilder);
        }

        #region DBSets
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Plans> Plans { get; set; }
        public DbSet<Membership> Memberships { get; set; }
        public DbSet<Session> Session { get; set; }


        #endregion
    }
}
