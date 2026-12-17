using GymManagementSystem.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations
{
    internal class TrainerConfigurations:GymUserConfigurations<Trainer> , IEntityTypeConfiguration<Trainer>
    {
        public void Configure(EntityTypeBuilder<Trainer> builder)
        {
            base.Configure(builder);
            builder.Property(t => t.Specialties).HasConversion(
                t => t.ToString(),
                t => (Specialties)Enum.Parse(typeof(Specialties), t)
                );
            builder.HasMany(t => t.Sessions).WithOne(s => s.Trainer).HasForeignKey(s=> s.TrainerId);
            builder.Property(t => t.CreateAt).HasColumnName("HireDate").HasDefaultValueSql("GetDate()");
        }
    }
}
