using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.UI;
using Microsoft.EntityFrameworkCore;
using TOEIC.Authorization.Roles;
using TOEIC.Entities;

namespace TOEIC.Toeic;

public interface IExamSessionAppService : IApplicationService
{
    Task<List<SessionDto>> GetList(string status);
    Task<SessionDto> Get(long id);
    Task<SessionDto> Save(SaveSessionInput input);
    Task Activate(long id);
    Task Stop(long id);
}

[AbpAuthorize]
public class ExamSessionAppService : TOEICAppServiceBase, IExamSessionAppService
{
    private readonly IRepository<ToeicExamSession, long> _sessions;
    private readonly IRepository<ToeicExamVersion, long> _versions;
    public ExamSessionAppService(IRepository<ToeicExamSession, long> sessions, IRepository<ToeicExamVersion, long> versions) { _sessions = sessions; _versions = versions; }

    private IQueryable<ToeicExamSession> Query() => _sessions.GetAll().IgnoreQueryFilters().Include(s => s.ExamVersion).ThenInclude(v => v.Exam);

    static SessionDto Map(ToeicExamSession s) => new()
    {
        Id = s.Id, Name = s.SessionName, ExamId = s.ExamVersion.ExamId, ExamVersionId = s.ExamVersionId, ExamCode = s.ExamVersion.Exam.ExamCode, ExamTitle = s.ExamVersion.Exam.Title,
        TotalQuestions = s.ExamVersion.TotalQuestions, DurationMinutes = s.DurationMinutes, StartAt = s.StartAt, EndAt = s.EndAt, Status = s.Status == ExamSessionStatus.Closed && s.EndAt > DateTime.Now ? "Stopped" : s.Status.ToString(),
    };

    /// <summary>Ca đang hoạt động đã quá giờ kết thúc thì chuyển thành Closed.</summary>
    private async Task CloseExpired()
    {
        var now = DateTime.Now;
        var expired = await _sessions.GetAll().Where(s => (s.Status == ExamSessionStatus.Active || s.Status == ExamSessionStatus.Scheduled) && s.EndAt < now).ToListAsync();
        foreach (var s in expired) s.Status = ExamSessionStatus.Closed;
        if (expired.Count > 0) await CurrentUnitOfWork.SaveChangesAsync();
    }

    public async Task<List<SessionDto>> GetList(string status)
    {
        await EnsureLecturerAccessAsync();
        await CloseExpired();
        var q = Query();
        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<ExamSessionStatus>(status, out var st)) q = q.Where(s => s.Status == st);
        return (await q.OrderByDescending(s => s.StartAt).ToListAsync()).Select(Map).ToList();
    }

    public async Task<SessionDto> Get(long id)
    {
        await EnsureLecturerAccessAsync();
        return Map(await Query().FirstOrDefaultAsync(s => s.Id == id) ?? throw new UserFriendlyException("Không tìm thấy ca thi."));
    }

    static void ValidateInput(SaveSessionInput i)
    {
        if (string.IsNullOrWhiteSpace(i.Name)) throw new UserFriendlyException("Tên ca thi không được để trống.");
        if (i.Name.Length > 200) throw new UserFriendlyException("Tên ca thi tối đa 200 ký tự.");
        if (i.EndAt <= i.StartAt) throw new UserFriendlyException("Thời gian kết thúc phải sau thời gian bắt đầu.");
        if (i.DurationMinutes <= 0) throw new UserFriendlyException("Thời gian làm bài phải lớn hơn 0.");
    }

    public async Task<SessionDto> Save(SaveSessionInput input)
    {
        await EnsureLecturerAccessAsync();
        ValidateInput(input);
        var vid = await _versions.GetAll().Where(v => v.ExamId == input.ExamId && !v.Exam.IsDeleted).OrderByDescending(v => v.VersionNumber).Select(v => (long?)v.Id).FirstOrDefaultAsync()
            ?? throw new UserFriendlyException("Không tìm thấy đề thi.");
        ToeicExamSession s;
        if (input.Id is > 0)
        {
            s = await _sessions.GetAsync(input.Id.Value);
            if (s.Status != ExamSessionStatus.Draft && !(s.Status == ExamSessionStatus.Closed && s.EndAt > DateTime.Now)) throw new UserFriendlyException("Chỉ sửa được ca thi ở trạng thái bản nháp hoặc đã ngừng.");
        }
        else { s = new ToeicExamSession { Status = ExamSessionStatus.Draft }; await _sessions.InsertAsync(s); }
        s.SessionName = input.Name.Trim(); s.ExamVersionId = vid; s.StartAt = input.StartAt; s.EndAt = input.EndAt; s.DurationMinutes = input.DurationMinutes;
        await CurrentUnitOfWork.SaveChangesAsync();
        return await Get(s.Id);
    }

    public async Task Activate(long id)
    {
        await EnsureLecturerAccessAsync();
        var s = await Query().FirstOrDefaultAsync(x => x.Id == id) ?? throw new UserFriendlyException("Không tìm thấy ca thi.");
        if (s.Status != ExamSessionStatus.Draft && s.Status != ExamSessionStatus.Closed) throw new UserFriendlyException("Chỉ kích hoạt được ca thi ở trạng thái bản nháp hoặc đã ngừng.");
        if (s.ExamVersion.Status != ExamVersionStatus.Published) throw new UserFriendlyException("Đề thi chưa được xuất bản. Hãy xuất bản đề trước khi kích hoạt ca thi.");
        if (s.ExamVersion.Exam.IsDeleted) throw new UserFriendlyException("Đề thi của ca này đã bị xóa.");
        if (s.EndAt <= DateTime.Now) throw new UserFriendlyException("Khung giờ ca thi đã qua.");
        s.Status = ExamSessionStatus.Active;
    }

    public async Task Stop(long id)
    {
        await EnsureLecturerAccessAsync();
        var s = await _sessions.GetAsync(id);
        if (s.Status != ExamSessionStatus.Active && s.Status != ExamSessionStatus.Scheduled) throw new UserFriendlyException("Chỉ ngừng được ca thi đang hoạt động.");
        s.Status = ExamSessionStatus.Closed;
    }
}

public interface IStatsAppService : IApplicationService
{
    Task<DashboardDto> GetDashboard();
    Task<StatsDto> GetStats(StatsInput input);
    Task<List<SessionAttemptResultDto>> GetAttemptResults(StatsInput input);
}

[AbpAuthorize]
public class StatsAppService : TOEICAppServiceBase, IStatsAppService
{
    private readonly IRepository<ToeicExam, long> _exams;
    private readonly IRepository<ToeicExamVersion, long> _versions;
    private readonly IRepository<ToeicExamSession, long> _sessions;
    private readonly IRepository<ToeicExamAttempt, long> _attempts;
    private readonly IRepository<ToeicAttemptAnswer, long> _answers;
    private readonly IRepository<StudentProfile, long> _studentProfiles;
    public StatsAppService(IRepository<ToeicExam, long> exams, IRepository<ToeicExamVersion, long> versions, IRepository<ToeicExamSession, long> sessions, IRepository<ToeicExamAttempt, long> attempts, IRepository<ToeicAttemptAnswer, long> answers, IRepository<StudentProfile, long> studentProfiles)
    { _exams = exams; _versions = versions; _sessions = sessions; _attempts = attempts; _answers = answers; _studentProfiles = studentProfiles; }

    public async Task<List<SessionAttemptResultDto>> GetAttemptResults(StatsInput input)
    {
        await EnsureLecturerAccessAsync();
        var from = (input.From ?? DateTime.Now.Date.AddDays(-6)).Date;
        var to = (input.To ?? DateTime.Now.Date).Date.AddDays(1);
        var query = _attempts.GetAll()
            .Include(a => a.StudentUser)
            .Where(a => a.StartedAt >= from && a.StartedAt < to);
        if (input.SessionId is > 0) query = query.Where(a => a.SessionId == input.SessionId);
        if (input.ExamId is > 0) query = query.Where(a => a.ExamVersion.ExamId == input.ExamId);

        var attempts = await query.OrderByDescending(a => a.StartedAt).Take(250).ToListAsync();
        if (attempts.Count == 0) return new List<SessionAttemptResultDto>();

        var userIds = attempts.Select(a => a.StudentUserId).Distinct().ToList();
        var profileCodes = await _studentProfiles.GetAll()
            .Where(p => userIds.Contains(p.UserId))
            .ToDictionaryAsync(p => p.UserId, p => p.StudentCode);

        return attempts.Select(a => new SessionAttemptResultDto
        {
            AttemptId = a.Id,
            StudentName = string.Join(" ", new[] { a.StudentUser.Name, a.StudentUser.Surname }.Where(n => !string.IsNullOrWhiteSpace(n))),
            StudentCode = profileCodes.TryGetValue(a.StudentUserId, out var code) ? code : null,
            Status = a.Status.ToString(),
            StartedAt = a.StartedAt,
            SubmittedAt = a.SubmittedAt,
            TotalQuestions = a.ExamVersion.TotalQuestions,
            TotalCorrect = a.TotalCorrect,
            TotalIncorrect = a.TotalIncorrect,
            TotalUnanswered = a.TotalUnanswered,
            RawScore = a.RawScore
        }).ToList();
    }

    static readonly (string Label, int Min, int Max)[] Bands =
    {
        ("0–24", 0, 24),
        ("25–49", 25, 49),
        ("50–74", 50, 74),
        ("75–100", 75, 100)
    };

    private static List<BucketDto> Buckets(IEnumerable<int> scores) =>
        Bands.Select(b => new BucketDto { Label = b.Label, Count = scores.Count(s => s >= b.Min && s <= b.Max) }).ToList();

    private static List<DailyPointDto> Daily(IEnumerable<DateTime> days, DateTime from, DateTime to)
    {
        var list = new List<DailyPointDto>();
        var set = days.ToList();
        for (var d = from.Date; d <= to.Date; d = d.AddDays(1)) list.Add(new DailyPointDto { Label = d.ToString("dd/MM"), Count = set.Count(x => x.Date == d) });
        return list;
    }

    public async Task<DashboardDto> GetDashboard()
    {
        await EnsureLecturerAccessAsync();
        var latest = _versions.GetAll().Where(v => !v.Exam.IsDeleted && v.VersionNumber == _versions.GetAll().Where(x => x.ExamId == v.ExamId).Max(x => x.VersionNumber));
        var now = DateTime.Now;
        var d = new DashboardDto
        {
            TotalExams = await latest.CountAsync(),
            PublishedExams = await latest.CountAsync(v => v.Status == ExamVersionStatus.Published),
            DraftExams = await latest.CountAsync(v => v.Status == ExamVersionStatus.Draft),
            ActiveSessions = await _sessions.CountAsync(s => s.Status == ExamSessionStatus.Active && s.EndAt >= now),
        };
        var done = _attempts.GetAll().Where(a => a.Status != AttemptStatus.InProgress);
        d.TotalAttempts = await done.CountAsync();
        var scores = (await done.Select(a => new { a.RawScore }).ToListAsync()).Select(a => (int)Math.Round(a.RawScore)).ToList();
        d.AverageScore = scores.Count == 0 ? 0 : (int)Math.Round(scores.Average());
        d.Buckets = Buckets(scores);
        var from = now.Date.AddDays(-6);
        d.Daily = Daily(await done.Where(a => a.StartedAt >= from).Select(a => a.StartedAt).ToListAsync(), from, now);
        d.RecentExams = (await latest.OrderByDescending(v => v.Exam.CreationTime).Take(3).Select(v => new { v.ExamId, v.Exam.Title, v.Exam.CreationTime, v.TotalQuestions, v.Status }).ToListAsync())
            .Select(v => new NamedItemDto
            {
                Id = v.ExamId, Title = v.Title, Meta = (v.CreationTime.Date == now.Date ? "Hôm nay" : v.CreationTime.ToString("dd/MM/yyyy")) + $" · {v.TotalQuestions} câu",
                StatusText = v.Status == ExamVersionStatus.Draft ? "Bản nháp" : v.Status == ExamVersionStatus.Published ? "Đã xuất bản" : "Ngừng hoạt động",
                StatusKind = v.Status == ExamVersionStatus.Draft ? "neutral" : v.Status == ExamVersionStatus.Published ? "info" : "warning",
            }).ToList();
        d.ActiveSessionItems = (await _sessions.GetAll().Where(s => s.Status == ExamSessionStatus.Active && s.EndAt >= now).OrderBy(s => s.StartAt).Take(3).Select(s => new { s.Id, s.SessionName, s.StartAt, s.EndAt }).ToListAsync())
            .Select(s => new NamedItemDto { Id = s.Id, Title = s.SessionName, Meta = $"{s.StartAt:dd/MM/yyyy} · {s.StartAt:HH:mm} – {s.EndAt:HH:mm}", StatusText = "Đang hoạt động", StatusKind = "success" }).ToList();
        return d;
    }

    public async Task<StatsDto> GetStats(StatsInput input)
    {
        await EnsureLecturerAccessAsync();
        var to = (input.To ?? DateTime.Now).Date.AddDays(1);
        var from = (input.From ?? DateTime.Now.Date.AddDays(-6)).Date;
        var q = _attempts.GetAll().Where(a => a.StartedAt >= from && a.StartedAt < to);
        if (input.SessionId is > 0) q = q.Where(a => a.SessionId == input.SessionId);
        if (input.ExamId is > 0) q = q.Where(a => a.ExamVersion.ExamId == input.ExamId);
        var all = await q.Select(a => new { a.Id, a.StartedAt, a.Status, a.RawScore, a.ExamVersion.TotalQuestions }).ToListAsync();
        var done = all.Where(a => a.Status != AttemptStatus.InProgress).ToList();
        var scores = done.Select(a => (int)Math.Round(a.RawScore)).ToList();
        var r = new StatsDto
        {
            TotalAttempts = all.Count, Completed = done.Count, CompletionRate = all.Count == 0 ? 0 : Math.Round(done.Count * 100.0 / all.Count, 1),
            Average = scores.Count == 0 ? null : (int)Math.Round(scores.Average()), Highest = scores.Count == 0 ? null : scores.Max(), Lowest = scores.Count == 0 ? null : scores.Min(),
            Buckets = Buckets(scores), Daily = Daily(all.Select(a => a.StartedAt), from, to.AddDays(-1)),
        };
        if (done.Count > 0)
        {
            var ids = done.Select(a => a.Id).ToList();
            var rows = await _answers.GetAll().Where(a => ids.Contains(a.AttemptId))
                .GroupBy(a => new { a.QuestionId, a.Question.QuestionNumber, a.Question.PartNumber, a.Question.QuestionText })
                .Select(g => new { g.Key.QuestionNumber, g.Key.PartNumber, g.Key.QuestionText, Answered = g.Count(), Wrong = g.Count(x => x.IsCorrect == false || x.IsCorrect == null) })
                .OrderByDescending(x => (double)x.Wrong / x.Answered).ThenBy(x => x.QuestionNumber).Take(10).ToListAsync();
            int rank = 0;
            r.TopWrong = rows.Select(x => new WrongQuestionDto { Rank = ++rank, Code = $"Q-{x.QuestionNumber:000}", Part = x.PartNumber, Text = x.QuestionText, Answered = x.Answered, Wrong = x.Wrong, WrongRate = Math.Round(x.Wrong * 100.0 / x.Answered, 1) }).ToList();
        }
        return r;
    }
}
