using ExaminationSystem.Domain.Entities.Attempt;
using ExaminationSystem.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExaminationSystem.Persistence.Configurations.Attempt
{
    public sealed class QuizAttemptConfiguration : IEntityTypeConfiguration<QuizAttempt>
    {
        public void Configure(EntityTypeBuilder<QuizAttempt> builder)
        {
            builder.ToTable("QuizAttempts", table =>
            {
                table.HasCheckConstraint(
                    "CK_QuizAttempts_Deadline_After_StartTime",
                    "[Deadline] > [StartTime]");

                table.HasCheckConstraint(
                    "CK_QuizAttempts_PassScoreSnapshot_Range",
                    "[PassScoreSnapshot] >= 0 AND [PassScoreSnapshot] <= 100");

                table.HasCheckConstraint(
                    "CK_QuizAttempts_Score_Range",
                    "[Score] IS NULL OR ([Score] >= 0 AND [Score] <= 100)");
            });

            builder.HasKey(qa => qa.Id);

            builder.Property(qa => qa.Status)
                .HasColumnType("nvarchar(20)")
                .HasConversion<string>()
                .HasMaxLength(20)
                .HasDefaultValue(AttemptStatus.InProgress)
                .IsRequired();

            builder.Property(qa => qa.Score)
                .HasColumnType("decimal(5,2)")
                .HasPrecision(5, 2)
                .IsRequired(false);

            builder.Property(qa => qa.PassScoreSnapshot)
                .HasColumnType("decimal(5,2)")
                .HasPrecision(5, 2)
                .IsRequired();

            builder.Property(qa => qa.QuizTitleSnapshot)
                .HasMaxLength(200)
                .IsRequired();

            // محاولة نشطة واحدة فقط للطالب عبر جميع الاختبارات
            builder.HasIndex(qa => qa.StudentId)
                .HasDatabaseName("IX_QuizAttempts_SingleActivePerStudent")
                .IsUnique()
                .HasFilter("[Status] = 'InProgress' AND [IsDeleted] = 0");

            builder.HasIndex(qa => new { 
                qa.Status, 
                qa.Deadline, 
                qa.IsDeleted 
            });

            builder.HasIndex(qa => new { 
                qa.StudentId, 
                qa.QuizId 
            });

            builder.HasIndex(qa => new { 
                qa.QuizId, 
                qa.Status, 
                qa.Deadline 
            });

            builder.HasIndex(qa => new { 
                qa.StudentId, 
                qa.SubmittedAt 
            });

            builder.HasOne(qa => qa.Student)
                .WithMany(u => u.QuizAttempts)
                .HasForeignKey(x => x.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(qa => qa.Quiz)
                .WithMany(q => q.QuizAttempts)
                .HasForeignKey(x => x.QuizId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(x => !x.IsDeleted);
        }
    }
}
