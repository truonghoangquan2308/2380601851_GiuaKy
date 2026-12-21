using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TOEIC.Entities;

namespace TOEIC.EntityFrameworkCore.Configurations;

public class ToeicExamAttemptConfiguration : IEntityTypeConfiguration<ToeicExamAttempt>
{
    public void Configure(EntityTypeBuilder<ToeicExamAttempt> builder)
    {
        builder.ToTable("ToeicExamAttempts", t =>
        {
            t.HasCheckConstraint("CK_ToeicExamAttempts_AttemptNumber", "[AttemptNumber] > 0");
            t.HasCheckConstraint("CK_ToeicExamAttempts_Status", "[Status] IN ('InProgress','Submitted','AutoSubmitted')");
            t.HasCheckConstraint("CK_ToeicExamAttempts_Submitted",
                "([Status] = 'InProgress' AND [SubmittedAt] IS NULL) OR ([Status] <> 'InProgress' AND [SubmittedAt] IS NOT NULL)");
            t.HasCheckConstraint("CK_ToeicExamAttempts_Deadline", "[DeadlineAt] > [StartedAt]");
            t.HasCheckConstraint("CK_ToeicExamAttempts_Counts",
                "[TotalCorrect] >= 0 AND [TotalIncorrect] >= 0 AND [TotalUnanswered] >= 0");
            t.HasCheckConstraint("CK_ToeicExamAttempts_RawScore", "[RawScore] >= 0");
        });

        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(x => x.RawScore).HasPrecision(6, 2);

        // Ca thi và phiên bản đề phải khớp nhau
        builder.HasOne(x => x.Session)
            .WithMany(x => x.Attempts)
            .HasForeignKey(x => new { x.SessionId, x.ExamVersionId })
            .HasPrincipalKey(s => new { s.Id, s.ExamVersionId })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ExamVersion)
            .WithMany()
            .HasForeignKey(x => x.ExamVersionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.StudentUser)
            .WithMany()
            .HasForeignKey(x => x.StudentUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.SessionId, x.StudentUserId, x.AttemptNumber })
            .IsUnique()
            .HasDatabaseName("UX_ToeicExamAttempts_Session_Student_No");

        builder.HasIndex(x => new { x.StudentUserId, x.SessionId })
            .HasDatabaseName("IX_ToeicExamAttempts_Student_Session");

        builder.HasIndex(x => new { x.SessionId, x.Status })
            .HasDatabaseName("IX_ToeicExamAttempts_Session_Status");

        builder.HasAlternateKey(x => new { x.Id, x.ExamVersionId }).HasName("AK_ToeicExamAttempts_Id_Exam");
    }
}
