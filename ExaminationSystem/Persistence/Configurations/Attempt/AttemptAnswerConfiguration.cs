using ExaminationSystem.Domain.Entities.Attempt;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExaminationSystem.Persistence.Configurations.Attempt
{
    public sealed class AttemptAnswerConfiguration : IEntityTypeConfiguration<AttemptAnswer>
    {
        public void Configure(EntityTypeBuilder<AttemptAnswer> builder)
        {
            builder.ToTable("AttemptAnswers");

            builder.HasKey(aa => aa.Id);

            // إجابة نشطة واحدة فقط لكل سؤال داخل المحاولة
            builder.HasIndex(aa => new { 
                aa.AttemptId, 
                aa.QuestionId 
            })
                .HasDatabaseName("IX_AttemptAnswers_AttemptId_QuestionId_Active")
                .IsUnique()
                .HasFilter("[IsDeleted] = 0");

            // علاقة مع QuizAttempts.Id 
            builder.HasOne(aa => aa.Attempt)
                .WithMany(qa => qa.AttemptAnswers)
                .HasForeignKey(aa => aa.AttemptId)
                .OnDelete(DeleteBehavior.Restrict);

            // علاقة مركبة مع لقطة السؤال AttemptQuestions (AttemptId, QuestionId)
            builder.HasOne(aa => aa.AttemptQuestion)
                .WithOne(aq => aq.AttemptAnswer)
                .HasForeignKey<AttemptAnswer>(aa => new { aa.AttemptId, aa.QuestionId })
                .OnDelete(DeleteBehavior.Restrict);

            // علاقة مركبة اختيارية (Nullable) تمنع ربط خيار من سؤال أو محاولة أخرى
            builder.HasOne(aa => aa.SelectedSnapshotOption)
                .WithMany(aqo => aqo.AttemptAnswers)
                .HasForeignKey(aa => new { aa.AttemptId, aa.QuestionId, aa.SelectedOptionId })
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(x => !x.IsDeleted && !x.Attempt.IsDeleted);
        }
    }
}
