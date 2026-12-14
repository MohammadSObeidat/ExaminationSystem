using ExaminationSystem.Domain.Entities.QuestionBank;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExaminationSystem.Persistence.Configurations.QuestionBank
{
    public class OptionConfiguration : IEntityTypeConfiguration<Option>
    {
        public void Configure(EntityTypeBuilder<Option> builder)
        {
            builder.ToTable("Options");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Text)
                .HasColumnType("nvarchar(max)")
                .IsRequired();

            builder.HasQueryFilter(x => !x.IsDeleted);
        }
    }
}
