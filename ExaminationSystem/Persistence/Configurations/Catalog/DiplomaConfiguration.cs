using ExaminationSystem.Domain.Entities.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExaminationSystem.Persistence.Configurations.Catalog
{
    public class DiplomaConfiguration : IEntityTypeConfiguration<Diploma>
    {
        public void Configure(EntityTypeBuilder<Diploma> builder)
        {
            builder.ToTable("Diplomas");

            builder.HasKey(d => d.Id);

            //builder.Property(d => d.Id)
            //       .HasColumnType("uniqueidentifier")
            //       .HasDefaultValueSql("NEWID()");

            builder.Property(d => d.Title)
                   .HasColumnType("nvarchar(200)")
                   .HasMaxLength(200)
                   .IsRequired();

            builder.Property(d => d.Description)
                   .HasColumnType("nvarchar(1000)")
                   .HasMaxLength(1000)
                   .IsRequired(false);

            builder.HasQueryFilter(d => !d.IsDeleted);
        }
    }
}
