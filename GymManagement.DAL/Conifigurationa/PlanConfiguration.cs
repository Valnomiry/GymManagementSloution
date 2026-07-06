using GymManagement.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagement.Conifigurationa
{
    public class PlanConfiguration : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(p => p.Name)
                .HasColumnType("varchar")
                .HasMaxLength(50);

            builder.Property(p => p.Description)
                .HasColumnType("varchar")
                .HasMaxLength (200);

            builder.Property(p => p.Price)
                .HasPrecision(10, 2);

            builder.Property(p => p.CreatedAt)
                .HasDefaultValueSql("GetDate()");

            builder.ToTable(tb =>
            {
                tb.HasCheckConstraint("PlanDurationCheck", "DurationDays between 1 and 365");
            });

            //var seededAt = new DateTime(2026, 5, 19, 21, 50, 54, DateTimeKind.Utc);
            //const string description = "Manage your gym membership packages";

            //builder.HasData(
            //    new Plan
            //    {
            //        Id = 1,
            //        Name = "Basic Plan",
            //        Description = description,
            //        Price = 300.00m,
            //        DurationDays = 30,
            //        IsActive = true,
            //        CreatedAt = seededAt
            //    },
            //    new Plan
            //    {
            //        Id = 2,
            //        Name = "Standard Plan",
            //        Description = description,
            //        Price = 400.00m,
            //        DurationDays = 30,
            //        IsActive = true,
            //        CreatedAt = seededAt
            //    },
            //    new Plan
            //    {
            //        Id = 3,
            //        Name = "Premium Plan",
            //        Description = description,
            //        Price = 500.00m,
            //        DurationDays = 30,
            //        IsActive = false,
            //        CreatedAt = seededAt
            //    });
        }
    }
}
