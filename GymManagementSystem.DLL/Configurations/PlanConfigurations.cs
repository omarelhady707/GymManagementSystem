using GymManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations
{
    internal class PlanConfigurations : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(p => p.Name).HasColumnType("varchar").HasMaxLength(50);
            builder.Property(p => p.Description).HasColumnType("varchar").HasMaxLength(200);
            builder.Property(p => p.CreateAt).HasDefaultValueSql("GetDate()");
            builder.ToTable(tb => tb.HasCheckConstraint("Plan-DurationCheck", "Duration between 1 and 365"));
            builder.HasMany(p => p.MemberShips).WithOne(ms => ms.Plan).HasForeignKey(ms => ms.PlanId);


        }
    }
}
