using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TOEIC.Entities;

namespace TOEIC.EntityFrameworkCore.Configurations;

public class ToeicQuestionOptionConfiguration : IEntityTypeConfiguration<ToeicQuestionOption>
{
    public void Configure(EntityTypeBuilder<ToeicQuestionOption> builder)
    {
        builder.ToTable("ToeicQuestionOptions", t =>
        {
            t.HasCheckConstraint("CK_ToeicQuestionOptions_Code", "[OptionCode] IN ('A','B','C','D')");
            t.HasCheckConstraint("CK_ToeicQuestionOptions_Order", "[DisplayOrder] BETWEEN 1 AND 4");
            t.HasCheckConstraint("CK_ToeicQuestionOptions_Content", "[Content] IS NOT NULL OR [ImagePath] IS NOT NULL");
        });

        builder.Property(x => x.OptionCode).HasColumnType("nchar(1)").IsRequired();
        builder.Property(x => x.Content).HasMaxLength(1000);
        builder.Property(x => x.ImagePath).HasMaxLength(500);

        builder.HasOne(x => x.Question)
            .WithMany(x => x.Options)
            .HasForeignKey(x => x.QuestionId)
            .OnDelete(DeleteBehavior.Cascade);

        // Mỗi câu tối đa một lựa chọn cho mỗi mã A/B/C/D
        builder.HasIndex(x => new { x.QuestionId, x.OptionCode })
            .IsUnique()
            .HasDatabaseName("UX_ToeicQuestionOptions_Question_Code");

        builder.HasIndex(x => new { x.QuestionId, x.DisplayOrder })
            .IsUnique()
            .HasDatabaseName("UX_ToeicQuestionOptions_Question_Order");

        builder.HasAlternateKey(x => new { x.Id, x.QuestionId }).HasName("AK_ToeicQuestionOptions_Id_Question");
    }
}
