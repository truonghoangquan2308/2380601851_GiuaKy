using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TOEIC.Entities;

namespace TOEIC.EntityFrameworkCore.Configurations;

public class ToeicQuestionAnswerKeyConfiguration : IEntityTypeConfiguration<ToeicQuestionAnswerKey>
{
    public void Configure(EntityTypeBuilder<ToeicQuestionAnswerKey> builder)
    {
        builder.ToTable("ToeicQuestionAnswerKeys");

        // 1-1: mỗi câu đúng một bản ghi đáp án
        builder.HasOne(x => x.Question)
            .WithOne(x => x.AnswerKey)
            .HasForeignKey<ToeicQuestionAnswerKey>(x => x.QuestionId)
            .OnDelete(DeleteBehavior.Restrict);

        // Đáp án đúng phải thuộc đúng câu hỏi đó
        builder.HasOne(x => x.CorrectOption)
            .WithMany()
            .HasForeignKey(x => new { x.CorrectOptionId, x.QuestionId })
            .HasPrincipalKey(o => new { o.Id, o.QuestionId })
            .OnDelete(DeleteBehavior.Restrict);
    }
}
