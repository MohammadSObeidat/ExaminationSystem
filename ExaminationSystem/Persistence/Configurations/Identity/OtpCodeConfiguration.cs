using ExaminationSystem.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExaminationSystem.Persistence.Configurations.Identity
{
    public class OtpCodeConfiguration : IEntityTypeConfiguration<OtpCode>
    {
        public void Configure(EntityTypeBuilder<OtpCode> builder)
        {
            builder.ToTable("OtpCodes", table =>
            {
                table.HasCheckConstraint(
                    "CK_OtpCodes_AttemptCount_NonNegative",
                    "[AttemptCount] >= 0");
            });

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Email)
                .HasColumnType("nvarchar(320)")
                .HasMaxLength(320)
                .IsRequired();

            builder.HasIndex(x => x.Email)
               .IsUnique()
               .HasFilter("[IsUsed] = 0 AND [IsDeleted] = 0");

            builder.HasIndex(x => new { 
                x.Email, 
                x.IsResend, 
                x.CreatedAt 
            });

            builder.HasQueryFilter(x => !x.IsDeleted);
        }
    }
}
