using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TOEIC.Entities;

namespace TOEIC.EntityFrameworkCore.Configurations;

public class ToeicExamVersionConfiguration : IEntityTypeConfiguration<ToeicExamVersion>
{
    public void Configure(EntityTypeBuilder<ToeicExamVersion> builder)
    {
        builder.ToTable("ToeicExamVersions", t =>
        {
            t.HasCheckConstraint("CK_ToeicExamVersions_VersionNumber", "[VersionNumber] > 0");
            t.HasCheckConstraint("CK_ToeicExamVersions_Duration", "[DurationMinutes] > 0");
            t.HasCheckConstraint("CK_ToeicExamVersions_TotalQuestions", "[TotalQuestions] > 0");
            t.HasCheckConstraint("CK_ToeicExamVersions_Status", "[Status] IN ('Draft','Published','Archived')");
            // Draft: chưa có PublishedAt; Published/Archived: bắt buộc có PublishedAt
            t.HasCheckConstraint("CK_ToeicExamVersions_PublishedAt",
                "([Status] = 'Draft' AND [PublishedAt] IS NULL) OR ([Status] IN ('Published','Archived') AND [PublishedAt] IS NOT NULL)");
        });

        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .HasDefaultValueSql("'Draft'")
            .IsRequired();

        builder.Property(x => x.DurationMinutes).HasDefaultValue(75);
        builder.Property(x => x.TotalQuestions).HasDefaultValue(100);
        builder.Property(x => x.ShuffleQuestions).HasDefaultValue(false);
        builder.Property(x => x.ShuffleAnswers).HasDefaultValue(false);

        builder.HasOne(x => x.Exam)
            .WithMany(x => x.Versions)
            .HasForeignKey(x => x.ExamId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.ExamId, x.VersionNumber })
            .IsUnique()
            .HasDatabaseName("UX_ToeicExamVersions_Exam_Version");

        builder.HasIndex(x => new { x.ExamId, x.Status })
            .HasDatabaseName("IX_ToeicExamVersions_Exam_Status");
    }
}
