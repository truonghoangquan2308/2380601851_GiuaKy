using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TOEIC.Entities;

namespace TOEIC.EntityFrameworkCore.Configurations;

public class ToeicPassageDocumentConfiguration : IEntityTypeConfiguration<ToeicPassageDocument>
{
    public void Configure(EntityTypeBuilder<ToeicPassageDocument> builder)
    {
        builder.ToTable("ToeicPassageDocuments", t =>
        {
            // Tài liệu phải có nội dung text hoặc ảnh
            t.HasCheckConstraint("CK_ToeicPassageDocuments_Content",
                "[Content] IS NOT NULL OR [ImagePath] IS NOT NULL");
        });

        builder.Property(x => x.DocumentType).HasMaxLength(50);
        builder.Property(x => x.Title).HasMaxLength(500);
        builder.Property(x => x.Content).HasColumnType("nvarchar(max)");
        builder.Property(x => x.ImagePath).HasMaxLength(500);

        builder.HasOne(x => x.PassageGroup)
            .WithMany(x => x.Documents)
            .HasForeignKey(x => x.PassageGroupId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new { x.PassageGroupId, x.DisplayOrder })
            .IsUnique()
            .HasDatabaseName("UX_ToeicPassageDocuments_Group_Order");
    }
}
