using ExaminationSystem.Domain.Entities.QuestionBank;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExaminationSystem.Persistence.Configurations.QuestionBank
{
    public class QuizQuestionConfiguration : IEntityTypeConfiguration<QuizQuestion>
    {
        public void Configure(EntityTypeBuilder<QuizQuestion> builder)
        {
            builder.ToTable("QuizQuestions", table =>
            {
                table.HasCheckConstraint(
                    "CK_QuestionOptions_OrderIndex_NonNegative",
                    "[OrderIndex] >= 0");
            });

            builder.HasKey(qq => new { 
                qq.QuizId, 
                qq.QuestionId 
            });

            builder.HasIndex(qq => new { 
                qq.QuestionId, 
                qq.IsDeleted 
            });

            builder.HasIndex(qq => new { 
                qq.QuizId, 
                qq.OrderIndex 
            })
                .IsUnique()
                .HasFilter("[IsDeleted] = 0");

            builder.HasOne(qq => qq.Quiz)
                .WithMany(q => q.QuizQuestions)
                .HasForeignKey(qq => qq.QuizId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(qq => qq.Question)
                .WithMany(q => q.QuizQuestions)
                .HasForeignKey(qq => qq.QuestionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(qq => !qq.IsDeleted);
        }
    }
}
