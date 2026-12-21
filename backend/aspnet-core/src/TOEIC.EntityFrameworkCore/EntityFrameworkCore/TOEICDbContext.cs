using Abp.Zero.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TOEIC.Authorization.Roles;
using TOEIC.Authorization.Users;
using TOEIC.Entities;
using TOEIC.MultiTenancy;

namespace TOEIC.EntityFrameworkCore;

public class TOEICDbContext : AbpZeroDbContext<Tenant, Role, User, TOEICDbContext>
{
    /* Bảng TOEIC nghiệp vụ. Tài khoản/vai trò dùng bảng ABP có sẵn (AbpUsers, AbpRoles...). */

    public DbSet<StudentProfile> StudentProfiles { get; set; }
    public DbSet<ToeicExam> ToeicExams { get; set; }
    public DbSet<ToeicExamVersion> ToeicExamVersions { get; set; }
    public DbSet<ToeicPassageGroup> ToeicPassageGroups { get; set; }
    public DbSet<ToeicPassageDocument> ToeicPassageDocuments { get; set; }
    public DbSet<ToeicQuestion> ToeicQuestions { get; set; }
    public DbSet<ToeicQuestionOption> ToeicQuestionOptions { get; set; }
    public DbSet<ToeicQuestionAnswerKey> ToeicQuestionAnswerKeys { get; set; }
    public DbSet<ToeicExamImport> ToeicExamImports { get; set; }
    public DbSet<ToeicExamSession> ToeicExamSessions { get; set; }
    public DbSet<ToeicExamAttempt> ToeicExamAttempts { get; set; }
    public DbSet<ToeicAttemptQuestion> ToeicAttemptQuestions { get; set; }
    public DbSet<ToeicAttemptOption> ToeicAttemptOptions { get; set; }
    public DbSet<ToeicAttemptAnswer> ToeicAttemptAnswers { get; set; }

    public TOEICDbContext(DbContextOptions<TOEICDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TOEICDbContext).Assembly);
    }
}
