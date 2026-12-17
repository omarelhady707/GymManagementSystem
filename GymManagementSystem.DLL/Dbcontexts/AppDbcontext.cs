using GymManagementSystem.Configurations;
using GymManagementSystem.DAL.Models;
using GymManagementSystem.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace GymManagementSystem.Dbcontexts
{
    public class AppDbcontext: IdentityDbContext<ApplicationUser>
    {
        public DbSet<Plan> Plans { get; set; }
        public DbSet<HealthRecord> HealthRecords { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public AppDbcontext(DbContextOptions<AppDbcontext> options)
         : base(options)
        {
        }
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    var config = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
        //    var conn = config.GetSection("constr").Value;
        //    optionsBuilder.UseSqlServer(conn);
        //}
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           base.OnModelCreating(modelBuilder);
           modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbcontext).Assembly);
            modelBuilder.Entity<ApplicationUser>(etp => { 
                etp.Property(e => e.FirstName).HasColumnType("varchar").HasMaxLength(50);
                etp.Property(e => e.LastName).HasColumnType("varchar").HasMaxLength(50);
            });

        }
    }
}
