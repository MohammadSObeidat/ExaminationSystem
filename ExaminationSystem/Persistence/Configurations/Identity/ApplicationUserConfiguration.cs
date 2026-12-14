using ExaminationSystem.Domain.Entities.Identity;
using ExaminationSystem.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExaminationSystem.Persistence.Configurations.Identity
{
    public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            builder.Property(u => u.FullName)
                .HasColumnType("nvarchar(100)")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(u => u.AccountStatus)
                .HasColumnType("nvarchar(20)")
                .HasConversion<string>()
                .HasMaxLength(20)
                .HasDefaultValue(AccountStatus.Pending)
                .IsRequired();

            builder.HasIndex(u => u.NormalizedEmail)
                .HasDatabaseName("EmailIndex")
                .IsUnique()
                .HasFilter("[NormalizedEmail] IS NOT NULL AND [IsDeleted] = 0");

            builder.HasQueryFilter(u => !u.IsDeleted);
        }
    }
}
