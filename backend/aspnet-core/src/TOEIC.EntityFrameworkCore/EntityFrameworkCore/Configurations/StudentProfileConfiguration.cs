using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TOEIC.Entities;

namespace TOEIC.EntityFrameworkCore.Configurations;

public class StudentProfileConfiguration : IEntityTypeConfiguration<StudentProfile>
{
    public void Configure(EntityTypeBuilder<StudentProfile> builder)
    {
        builder.ToTable("StudentProfiles");

        builder.Property(x => x.StudentCode).HasMaxLength(20).IsRequired();
        builder.Property(x => x.ClassName).HasMaxLength(50);

        builder.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.UserId).IsUnique().HasDatabaseName("UX_StudentProfiles_UserId");
        builder.HasIndex(x => x.StudentCode).IsUnique().HasDatabaseName("UX_StudentProfiles_StudentCode");
    }
}
