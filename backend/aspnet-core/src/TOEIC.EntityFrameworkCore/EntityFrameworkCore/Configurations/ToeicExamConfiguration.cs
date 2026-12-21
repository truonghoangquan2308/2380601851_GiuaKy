using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TOEIC.Entities;

namespace TOEIC.EntityFrameworkCore.Configurations;

public class ToeicExamConfiguration : IEntityTypeConfiguration<ToeicExam>
{
    public void Configure(EntityTypeBuilder<ToeicExam> builder)
    {
        builder.ToTable("ToeicExams");

        builder.Property(x => x.ExamCode).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Title).HasMaxLength(500).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(2000);

        // Mã đề duy nhất trong các đề chưa xóa mềm (đề đã xóa có thể tái dùng mã)
        builder.HasIndex(x => x.ExamCode)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0")
            .HasDatabaseName("UX_ToeicExams_ExamCode_Active");

        builder.HasIndex(x => x.IsDeleted).HasDatabaseName("IX_ToeicExams_IsDeleted");
    }
}
