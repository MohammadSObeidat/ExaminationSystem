using ExaminationSystem.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExaminationSystem.Persistence.Configurations.Identity
{
    public class PasswordResetOtpConfiguration : IEntityTypeConfiguration<PasswordResetOtp>
    {
        public void Configure(EntityTypeBuilder<PasswordResetOtp> builder)
        {
            builder.ToTable("PasswordResetOtps", table =>
            {
                table.HasCheckConstraint(
                    "CK_PasswordResetOtps_AttemptCount_NonNegative",
                    "[AttemptCount] >= 0");
            });

            builder.HasKey(x => x.Id);

            builder.Property(x => x.CodeHash)
                .HasColumnType("nvarchar(max)")
                .IsRequired();

            builder.HasIndex(x => x.UserId)
                .IsUnique()
                .HasFilter("[IsUsed] = 0 AND [IsDeleted] = 0");

            builder.HasOne(x => x.User)
                .WithMany(u => u.PasswordResetOtps)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(x => !x.IsDeleted);
        }
    }
}
