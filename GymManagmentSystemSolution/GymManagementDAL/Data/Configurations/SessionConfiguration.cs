using GymManagementDAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace GymManagementDAL.Data.Configurations
{
    internal class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.ToTable(Tb =>
            {
                Tb.HasCheckConstraint("SessionCapacityCheck", "Capacity between 1 and 25");
                Tb.HasCheckConstraint("SessionEndDateCheck", "EndDate > StartDate"); 
            });

            // One to many Realtions is not needed here but for not conflict if we add more relations

            // Session - Category
            builder.HasOne(S => S.SessionCategory)
                .WithMany(C => C.Sessions)
                .HasForeignKey(S => S.CategoryId);

            // Session - Trainer
            builder.HasOne(S => S.SessionTrainer)
                   .WithMany(T => T.Sessions)
                   .HasForeignKey(S => S.TrainerId);
        }
    }
}
