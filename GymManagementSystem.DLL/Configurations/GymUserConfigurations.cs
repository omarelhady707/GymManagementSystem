using GymManagementSystem.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementSystem.Configurations
{
    internal class GymUserConfigurations<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.UseTpcMappingStrategy();
            builder.OwnsOne(u => u.Address, ad =>
            {
                ad.Property(ad => ad.BuildingNumber).HasColumnType("int").HasColumnName("Building_Number");
                ad.Property(ad => ad.Street).HasColumnType("varchar").HasMaxLength(30).HasColumnName("Street");
                ad.Property(ad => ad.City).HasColumnType("varchar").HasMaxLength(30).HasColumnName("City");
            }
            );
            builder.Property(u => u.Gender).HasConversion(
                g => g.ToString()
                , g => (Gender)Enum.Parse(typeof(Gender), g)
                );
            builder.Property(u => u.Name).HasColumnType("varchar").HasMaxLength(50);
            builder.Property(u => u.Email).HasColumnType("varchar").HasMaxLength(100);
            builder.Property(u => u.Phone).HasColumnType("varchar").HasMaxLength(11);
            builder.HasIndex(u => u.Name).IsUnique();
            builder.HasIndex(u => u.Email).IsUnique();
            builder.ToTable(
                tb =>
                {
                    tb.HasCheckConstraint("EmailCheck", "Email like '_%@_%._%'");
                    tb.HasCheckConstraint("PhoneCheck", "Phone like '01[0125][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'");
                    
                }
                );
                
        }

  
    }
}
