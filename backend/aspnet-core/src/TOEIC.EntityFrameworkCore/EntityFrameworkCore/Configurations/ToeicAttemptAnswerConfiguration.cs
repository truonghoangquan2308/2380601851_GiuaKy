using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TOEIC.Entities;

namespace TOEIC.EntityFrameworkCore.Configurations;

public class ToeicAttemptAnswerConfiguration : IEntityTypeConfiguration<ToeicAttemptAnswer>
{
    public void Configure(EntityTypeBuilder<ToeicAttemptAnswer> builder)
    {
        // Bảng có trigger khóa bài đã nộp: báo EF không dùng OUTPUT trực tiếp khi lưu.
        builder.ToTable("ToeicAttemptAnswers", t => t.HasTrigger("TR_ToeicAttemptAnswers_LockSubmitted"));

        builder.HasOne(x => x.Attempt)
            .WithMany(x => x.Answers)
            .HasForeignKey(x => x.AttemptId)
            .OnDelete(DeleteBehavior.Restrict);

        // Câu trả lời phải thuộc bài làm
        builder.HasOne<ToeicAttemptQuestion>()
            .WithMany()
            .HasForeignKey(x => new { x.AttemptId, x.QuestionId })
            .HasPrincipalKey(q => new { q.AttemptId, q.QuestionId })
            .OnDelete(DeleteBehavior.Restrict);

        // Lựa chọn đã chọn phải là một lựa chọn đã hiển thị trong chính lượt thi đó (NULL = chưa trả lời)
        builder.HasOne<ToeicAttemptOption>()
            .WithMany()
            .HasForeignKey(x => new { x.AttemptId, x.QuestionId, x.SelectedOptionId })
            .HasPrincipalKey(o => new { o.AttemptId, o.QuestionId, o.OptionId })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Question)
            .WithMany()
            .HasForeignKey(x => x.QuestionId)
            .OnDelete(DeleteBehavior.Restrict);

        // Mỗi cặp (bài làm, câu) có đúng một dòng: cho phép đổi đáp án trước khi nộp
        builder.HasIndex(x => new { x.AttemptId, x.QuestionId })
            .IsUnique()
            .HasDatabaseName("UX_ToeicAttemptAnswers_Attempt_Question");

        // Thống kê câu trả lời sai (Top 10)
        builder.HasIndex(x => new { x.QuestionId, x.IsCorrect })
            .HasDatabaseName("IX_ToeicAttemptAnswers_Question_IsCorrect");
    }
}
