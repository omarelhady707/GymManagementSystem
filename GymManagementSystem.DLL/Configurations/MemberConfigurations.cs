using GymManagementSystem.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations
{
    internal class MemberConfigurations :GymUserConfigurations<Member> , IEntityTypeConfiguration<Member>
    {
        public void Configure(EntityTypeBuilder<Member> builder)
        {
            base.Configure(builder);
            builder.HasMany(m=>m.MemberShips).WithOne(ms=>ms.Member).HasForeignKey(m=>m.MemberId);
            builder.HasOne(m=>m.HealthRecord).WithOne(h=>h.Member)
                .HasForeignKey<Member>(m=>m.HealthRecordId);
            builder.HasMany(m => m.Bookings).WithOne(ms => ms.Member)
                .HasForeignKey(ms => ms.MemberId);
            builder.Property(m=>m.CreateAt).HasColumnName("JoinDate").HasDefaultValueSql("GetDate()");
        }
    }
}
