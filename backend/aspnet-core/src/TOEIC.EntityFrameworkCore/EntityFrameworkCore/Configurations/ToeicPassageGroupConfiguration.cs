using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TOEIC.Entities;

namespace TOEIC.EntityFrameworkCore.Configurations;

public class ToeicPassageGroupConfiguration : IEntityTypeConfiguration<ToeicPassageGroup>
{
    public void Configure(EntityTypeBuilder<ToeicPassageGroup> builder)
    {
        builder.ToTable("ToeicPassageGroups", t =>
        {
            t.HasCheckConstraint("CK_ToeicPassageGroups_Part", "[PartNumber] IN (5,6,7)");
            t.HasCheckConstraint("CK_ToeicPassageGroups_GroupNumber", "[GroupNumber] > 0");
        });

        builder.Property(x => x.Title).HasMaxLength(500);
        builder.Property(x => x.Instructions).HasMaxLength(2000);

        builder.HasOne(x => x.ExamVersion)
            .WithMany(x => x.PassageGroups)
            .HasForeignKey(x => x.ExamVersionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.ExamVersionId, x.PartNumber, x.GroupNumber })
            .IsUnique()
            .HasDatabaseName("UX_ToeicPassageGroups_Version_Part_Group");

        builder.HasAlternateKey(x => new { x.Id, x.ExamVersionId }).HasName("AK_ToeicPassageGroups_Id_Exam");
    }
}
