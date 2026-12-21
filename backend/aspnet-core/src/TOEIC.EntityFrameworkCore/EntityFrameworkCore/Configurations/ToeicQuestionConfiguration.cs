using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TOEIC.Entities;

namespace TOEIC.EntityFrameworkCore.Configurations;

public class ToeicQuestionConfiguration : IEntityTypeConfiguration<ToeicQuestion>
{
    public void Configure(EntityTypeBuilder<ToeicQuestion> builder)
    {
        builder.ToTable("ToeicQuestions", t =>
        {
            t.HasCheckConstraint("CK_ToeicQuestions_Part", "[PartNumber] IN (5,6,7)");
            t.HasCheckConstraint("CK_ToeicQuestions_QuestionNumber", "[QuestionNumber] > 0");
            // Part 6/7 bắt buộc thuộc một nhóm bài đọc
            t.HasCheckConstraint("CK_ToeicQuestions_PassageGroup",
                "[PartNumber] = 5 OR [PassageGroupId] IS NOT NULL");
            // Part 6 chỉ có số thứ tự; các part khác phải có nội dung câu hỏi
            t.HasCheckConstraint("CK_ToeicQuestions_Text",
                "[PartNumber] = 6 OR [QuestionText] IS NOT NULL");
            t.HasCheckConstraint("CK_ToeicQuestions_Placeholder",
                "[PartNumber] <> 6 OR [PlaceholderKey] IS NOT NULL");
        });

        builder.Property(x => x.QuestionText).HasMaxLength(2000);
        builder.Property(x => x.HintText).HasMaxLength(2000);
        builder.Property(x => x.PlaceholderKey).HasMaxLength(20);

        builder.HasOne(x => x.ExamVersion)
            .WithMany(x => x.Questions)
            .HasForeignKey(x => x.ExamVersionId)
            .OnDelete(DeleteBehavior.Restrict);

        // Ràng buộc: nhóm bài đọc phải thuộc cùng phiên bản đề
        builder.HasOne(x => x.PassageGroup)
            .WithMany(x => x.Questions)
            .HasForeignKey(x => new { x.PassageGroupId, x.ExamVersionId })
            .HasPrincipalKey(g => new { g.Id, g.ExamVersionId })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.ExamVersionId, x.QuestionNumber })
            .IsUnique()
            .HasDatabaseName("UX_ToeicQuestions_Version_Number");

        builder.HasIndex(x => new { x.ExamVersionId, x.PartNumber, x.DisplayOrder })
            .HasDatabaseName("IX_ToeicQuestions_Version_Part_Order");

        builder.HasIndex(x => x.PassageGroupId).HasDatabaseName("IX_ToeicQuestions_PassageGroup");

        builder.HasAlternateKey(x => new { x.Id, x.ExamVersionId }).HasName("AK_ToeicQuestions_Id_Exam");
    }
}
