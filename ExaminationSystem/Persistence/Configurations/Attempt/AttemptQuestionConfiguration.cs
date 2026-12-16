using ExaminationSystem.Domain.Entities.Attempt;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExaminationSystem.Persistence.Configurations.Attempt
{
    public class AttemptQuestionConfiguration : IEntityTypeConfiguration<AttemptQuestion>
    {
        public void Configure(EntityTypeBuilder<AttemptQuestion> builder)
        {
            builder.ToTable("AttemptQuestions", table =>
            {
                table.HasCheckConstraint(
                    "CK_AttemptQuestions_OrderIndex_NonNegative",
                    "[OrderIndex] >= 0");
            });

            builder.HasKey(aq => new { aq.AttemptId, aq.QuestionId });

            builder.HasIndex(aq => new { aq.AttemptId, aq.OrderIndex })
                .HasDatabaseName("IX_AttemptQuestions_AttemptId_OrderIndex")
                .IsUnique();

            builder.HasIndex(aq => aq.QuestionId)
                .HasDatabaseName("IX_AttemptQuestions_QuestionId");

            builder.HasOne(aq => aq.Attempt)
                .WithMany(qa => qa.AttemptQuestions)
                .HasForeignKey(aq => aq.AttemptId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(aq => aq.Question)
                .WithMany(q => q.AttemptQuestion)
                .HasForeignKey(aq => aq.QuestionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(aq => !aq.Attempt.IsDeleted);
        }
    }
}
