using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TOEIC.Entities;

namespace TOEIC.EntityFrameworkCore.Configurations;

public class ToeicAttemptQuestionConfiguration : IEntityTypeConfiguration<ToeicAttemptQuestion>
{
    public void Configure(EntityTypeBuilder<ToeicAttemptQuestion> builder)
    {
        builder.ToTable("ToeicAttemptQuestions", t =>
        {
            t.HasCheckConstraint("CK_ToeicAttemptQuestions_Order", "[DisplayOrder] > 0");
        });

        builder.HasOne(x => x.Attempt)
            .WithMany(x => x.Questions)
            .HasForeignKey(x => new { x.AttemptId, x.ExamVersionId })
            .HasPrincipalKey(a => new { a.Id, a.ExamVersionId })
            .OnDelete(DeleteBehavior.Restrict);

        // Câu hỏi phải thuộc đúng phiên bản đề của bài làm
        builder.HasOne(x => x.Question)
            .WithMany()
            .HasForeignKey(x => new { x.QuestionId, x.ExamVersionId })
            .HasPrincipalKey(q => new { q.Id, q.ExamVersionId })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.AttemptId, x.DisplayOrder })
            .IsUnique()
            .HasDatabaseName("UX_ToeicAttemptQuestions_Attempt_Order");

        builder.HasAlternateKey(x => new { x.AttemptId, x.QuestionId }).HasName("AK_ToeicAttemptQuestions_Attempt_Question");
    }
}
