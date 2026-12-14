using ExaminationSystem.Domain.Entities.Catalog;
using ExaminationSystem.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExaminationSystem.Persistence.Configurations.Catalog
{
    public class QuizConfiguration : IEntityTypeConfiguration<Quiz>
    {
        public void Configure(EntityTypeBuilder<Quiz> builder)
        {
            builder.ToTable("Quizzes", table =>
            {
                table.HasCheckConstraint(
                    "CK_Quizzes_EndDate",
                    "[EndDate] > [StartDate]");

                table.HasCheckConstraint(
                    "CK_Quizzes_DurationMinutes",
                    "[DurationMinutes] > 0");

                table.HasCheckConstraint(
                    "CK_Quizzes_PassScore",
                    "[PassScore] >= 0 AND [PassScore] <= 100");

                table.HasCheckConstraint(
                    "CK_Quizzes_MaxAttempts",
                    "[MaxAttempts] IS NULL OR [MaxAttempts] > 0");
            });

            builder.HasKey(x => x.Id);

            builder.Property(x => x.DiplomaId)
                .HasColumnType("uniqueidentifier")
                .IsRequired();

            builder.Property(x => x.Title)
                .HasColumnType("nvarchar(200)")
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(x => x.Instructions)
                .HasColumnType("nvarchar(max)")
                .IsRequired(false);

            builder.Property(x => x.StartDate)
                .HasColumnType("datetime2")
                .IsRequired();

            builder.Property(x => x.EndDate)
                .HasColumnType("datetime2")
                .IsRequired();

            builder.Property(x => x.DurationMinutes)
                .HasColumnType("int")
                .IsRequired();

            builder.Property(x => x.PassScore)
                .HasColumnType("decimal(5,2)")
                .HasPrecision(5, 2)
                .HasDefaultValue(60.00m)
                .IsRequired();

            builder.Property(x => x.MaxAttempts)
                .HasColumnType("int")
                .IsRequired(false);

            builder.Property(x => x.Status)
                .HasColumnType("nvarchar(20)")
                .HasConversion<string>()
                .HasMaxLength(20)
                .HasDefaultValue(QuizStatus.Draft)
                .IsRequired();

            builder.Property(x => x.PublishedAt)
                .HasColumnType("datetime2")
                .IsRequired(false);

            builder.HasIndex(x => new
            {
                x.DiplomaId,
                x.Status,
                x.IsDeleted
            });

            builder.HasOne(q => q.Diploma)
                .WithMany(d => d.Quizzes)
                .HasForeignKey(q => q.DiplomaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(x => !x.IsDeleted);
        }
    }
}
