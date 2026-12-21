using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TOEIC.Entities;

namespace TOEIC.EntityFrameworkCore.Configurations;

public class ToeicExamSessionConfiguration : IEntityTypeConfiguration<ToeicExamSession>
{
    public void Configure(EntityTypeBuilder<ToeicExamSession> builder)
    {
        builder.ToTable("ToeicExamSessions", t =>
        {
            t.HasCheckConstraint("CK_ToeicExamSessions_Duration", "[DurationMinutes] > 0");
            t.HasCheckConstraint("CK_ToeicExamSessions_Time", "[EndAt] > [StartAt]");
            t.HasCheckConstraint("CK_ToeicExamSessions_Status", "[Status] IN ('Draft','Scheduled','Active','Closed')");
        });

        builder.Property(x => x.SessionName).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(20)
            .HasDefaultValueSql("'Draft'").IsRequired();

        builder.HasOne(x => x.ExamVersion)
            .WithMany(x => x.Sessions)
            .HasForeignKey(x => x.ExamVersionId)
            .OnDelete(DeleteBehavior.Restrict);

        // Danh sách ca thi đang hoạt động
        builder.HasIndex(x => new { x.Status, x.StartAt, x.EndAt })
            .HasDatabaseName("IX_ToeicExamSessions_Status_Time");

        builder.HasIndex(x => x.ExamVersionId).HasDatabaseName("IX_ToeicExamSessions_ExamVersion");

        builder.HasAlternateKey(x => new { x.Id, x.ExamVersionId }).HasName("AK_ToeicExamSessions_Id_Exam");
    }
}
