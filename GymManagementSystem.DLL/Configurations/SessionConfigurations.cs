using GymManagementSystem.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations
{
    internal class SessionConfigurations : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
          
            builder.HasMany(s=> s.Bookings).WithOne(ms => ms.Session)
                .HasForeignKey(ms => ms.SessionId);
            builder.ToTable(tb => {
                tb.HasCheckConstraint("CapacityCheck", "Capacity between 1 and 25");
                tb.HasCheckConstraint("EndDateCheck", "EndDate > StartDate");
                }
            );
        }
    }
}
