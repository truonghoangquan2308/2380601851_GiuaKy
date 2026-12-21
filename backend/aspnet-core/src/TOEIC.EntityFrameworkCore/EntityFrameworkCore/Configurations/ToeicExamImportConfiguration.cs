using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TOEIC.Entities;

namespace TOEIC.EntityFrameworkCore.Configurations;

public class ToeicExamImportConfiguration : IEntityTypeConfiguration<ToeicExamImport>
{
    public void Configure(EntityTypeBuilder<ToeicExamImport> builder)
    {
        builder.ToTable("ToeicExamImports", t =>
        {
            t.HasCheckConstraint("CK_ToeicExamImports_Hash", "LEN([FileHash]) = 64");
        });

        builder.Property(x => x.OriginalFileName).HasMaxLength(260).IsRequired();
        builder.Property(x => x.FileHash).HasColumnType("nchar(64)").IsRequired();
        builder.Property(x => x.ParserVersion).HasMaxLength(20).IsRequired();

        builder.HasOne(x => x.ExamVersion)
            .WithMany(x => x.Imports)
            .HasForeignKey(x => x.ExamVersionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ImportedByUser)
            .WithMany()
            .HasForeignKey(x => x.ImportedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.ExamVersionId, x.FileHash })
            .IsUnique()
            .HasDatabaseName("UX_ToeicExamImports_Version_Hash");
    }
}
