using GymManagementDAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementDAL.Data.Configurations
{
    internal class GymUserConfiguration<T> : IEntityTypeConfiguration<T> where T : GymUser // if you type Gym User will be a table in database
    { // we configure it where it is a GymUser so you can deal with it is properties
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(U => U.Name).
                HasColumnType("varchar")
                .HasMaxLength(50);

            builder.Property(U => U.Email).
                HasColumnType("varchar")
                .HasMaxLength(100);

            builder.Property(U => U.Phone).
                HasColumnType("varchar")
                .HasMaxLength(11);

            builder.ToTable(Tb =>
            {
                Tb.HasCheckConstraint("GymUserValidEmailCheck", "Email Like '_%@_%._%'");
                Tb.HasCheckConstraint("GymUserValidPhoneCheck", "Phone Like '01%' and Phone Not Like '%[^0-9]%'"); // just numbers
            });

            builder.HasIndex(U => U.Email).IsUnique();
            builder.HasIndex(U => U.Phone).IsUnique();

            builder.OwnsOne(U => U.Address, AddressBuilder =>
            {
                AddressBuilder.Property(A => A.Street)
                               .HasColumnName("Street")
                               .HasColumnType("varchar")
                               .HasMaxLength(30);

                AddressBuilder.Property(A => A.City)
                               .HasColumnName("City")
                               .HasColumnType("varchar")
                               .HasMaxLength(30);

                AddressBuilder.Property(A => A.BuildingNumber)
                               .HasColumnName("BuildingNumber");
            });
        }
    }
}
