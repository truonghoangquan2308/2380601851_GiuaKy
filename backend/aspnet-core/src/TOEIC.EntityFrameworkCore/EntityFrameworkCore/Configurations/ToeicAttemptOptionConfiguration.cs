using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TOEIC.Entities;

namespace TOEIC.EntityFrameworkCore.Configurations;

public class ToeicAttemptOptionConfiguration : IEntityTypeConfiguration<ToeicAttemptOption>
{
    public void Configure(EntityTypeBuilder<ToeicAttemptOption> builder)
    {
        builder.ToTable("ToeicAttemptOptions", t =>
        {
            t.HasCheckConstraint("CK_ToeicAttemptOptions_Order", "[DisplayOrder] BETWEEN 1 AND 4");
            t.HasCheckConstraint("CK_ToeicAttemptOptions_Label", "[DisplayLabel] IN ('A','B','C','D')");
        });

        builder.Property(x => x.DisplayLabel).HasColumnType("nchar(1)").IsRequired();

        builder.HasOne(x => x.Attempt)
            .WithMany(x => x.Options)
            .HasForeignKey(x => x.AttemptId)
            .OnDelete(DeleteBehavior.Restrict);

        // Lựa chọn phải thuộc câu đã nằm trong bài làm
        builder.HasOne<ToeicAttemptQuestion>()
            .WithMany()
            .HasForeignKey(x => new { x.AttemptId, x.QuestionId })
            .HasPrincipalKey(q => new { q.AttemptId, q.QuestionId })
            .OnDelete(DeleteBehavior.Restrict);

        // Lựa chọn gốc phải thuộc đúng câu hỏi đó
        builder.HasOne(x => x.Option)
            .WithMany()
            .HasForeignKey(x => new { x.OptionId, x.QuestionId })
            .HasPrincipalKey(o => new { o.Id, o.QuestionId })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.AttemptId, x.QuestionId, x.DisplayOrder })
            .IsUnique()
            .HasDatabaseName("UX_ToeicAttemptOptions_Attempt_Question_Order");

        builder.HasIndex(x => new { x.AttemptId, x.QuestionId, x.DisplayLabel })
            .IsUnique()
            .HasDatabaseName("UX_ToeicAttemptOptions_Attempt_Question_Label");

        builder.HasAlternateKey(x => new { x.AttemptId, x.QuestionId, x.OptionId })
            .HasName("AK_ToeicAttemptOptions_Attempt_Question_Option");
    }
}
