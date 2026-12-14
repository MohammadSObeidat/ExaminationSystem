using ExaminationSystem.Domain.Entities.QuestionBank;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExaminationSystem.Persistence.Configurations.QuestionBank
{
    public class QuestionOptionConfiguration : IEntityTypeConfiguration<QuestionOption>
    {
        public void Configure(EntityTypeBuilder<QuestionOption> builder)
        {
            builder.ToTable("QuestionOptions", table =>
            {
                table.HasCheckConstraint(
                    "CK_QuestionOptions_OrderIndex_NonNegative",
                    "[OrderIndex] >= 0");
            });

            builder.HasKey(qo => new { qo.QuestionId, qo.OptionId });

            builder.Property(qo => qo.IsCorrect)
                .HasColumnType("bit")
                .HasDefaultValue(false)
                .IsRequired();

            builder.Property(qo => qo.OrderIndex)
                .HasColumnType("int")
                .HasDefaultValue(0)
                .IsRequired();

            builder.HasIndex(qo => new { qo.OptionId, qo.IsDeleted });

            builder.HasIndex(qo => new { qo.QuestionId, qo.OrderIndex })
                .IsUnique()
                .HasFilter("[IsDeleted] = 0");

            builder.HasIndex(qo => qo.QuestionId)
                .IsUnique()
                .HasFilter("[IsCorrect] = 1 AND [IsDeleted] = 0");

            builder.HasOne(qo => qo.Question)
                .WithMany(q => q.QuestionOptions)
                .HasForeignKey(qo => qo.QuestionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(qo => qo.Option)
                .WithMany(o => o.QuestionOptions)
                .HasForeignKey(qo => qo.OptionId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasQueryFilter(qo => !qo.IsDeleted);
        }
    }
}
