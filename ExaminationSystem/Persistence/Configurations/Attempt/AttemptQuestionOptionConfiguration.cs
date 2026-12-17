using ExaminationSystem.Domain.Entities.Attempt;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExaminationSystem.Persistence.Configurations.Attempt
{
    public class AttemptQuestionOptionConfiguration : IEntityTypeConfiguration<AttemptQuestionOption>
    {
        public void Configure(EntityTypeBuilder<AttemptQuestionOption> builder)
        {
            builder.ToTable("AttemptQuestionOptions", table =>
            {
                table.HasCheckConstraint(
                    "CK_AttemptQuestionOptions_OrderIndex_NonNegative",
                    "[OrderIndex] >= 0");
            });

            builder.HasKey(aqo => new { 
                aqo.AttemptId, 
                aqo.QuestionId, 
                aqo.OptionId 
            });

            builder.HasIndex(aqo => new { 
                aqo.AttemptId, 
                aqo.QuestionId, 
                aqo.OrderIndex 
            })
                .HasDatabaseName("IX_AttemptQuestionOptions_Attempt_Question_OrderIndex")
                .IsUnique();

            builder.HasIndex(aqo => new {
                aqo.AttemptId,
                aqo.QuestionId 
            })
                .IsUnique()
                .HasFilter("[IsCorrect] = 1");


            builder.HasOne(aqo => aqo.AttemptQuestion)
                .WithMany(aq => aq.AttemptQuestionOption)
                .HasForeignKey(aqo => new { aqo.AttemptId, aqo.QuestionId })
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(aqo => aqo.Option)
                .WithMany(o => o.AttemptQuestionOption)
                .HasForeignKey(aqo => aqo.OptionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(x => !x.AttemptQuestion.Attempt.IsDeleted);
        }
    }
}
