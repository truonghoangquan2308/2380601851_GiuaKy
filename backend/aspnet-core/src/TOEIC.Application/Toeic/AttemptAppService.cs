using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Authorization;
using Abp.BackgroundJobs;
using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.Runtime.Session;
using Abp.Dependency;
using Abp.UI;
using Microsoft.EntityFrameworkCore;
using TOEIC.Entities;

namespace TOEIC.Toeic;

public interface IAttemptAppService : IApplicationService
{
    Task<List<SessionDto>> GetAvailableSessions();
    Task<AttemptDto> Start(StartAttemptInput input);
    Task<AttemptDto> Get(long attemptId);
    Task<List<AttemptHistoryDto>> GetMyAttempts();
    Task<List<AttemptQuestionDto>> GetQuestions(long attemptId);
    Task SaveAnswer(SaveAttemptAnswerInput input);
    Task<HintDto> GetHint(long attemptId, long questionId);
    Task<AttemptResultDto> Submit(SubmitAttemptInput input);
    Task<AttemptResultDto> GetResult(long attemptId);
}

public interface IAttemptExpirationService
{
    Task AutoSubmit(long attemptId);
}

[Serializable]
public class AutoSubmitAttemptJobArgs
{
    public long AttemptId { get; set; }
}

public class AutoSubmitAttemptJob : IAsyncBackgroundJob<AutoSubmitAttemptJobArgs>, ITransientDependency
{
    private readonly IAttemptExpirationService _attemptExpirationService;

    public AutoSubmitAttemptJob(IAttemptExpirationService attemptExpirationService)
    {
        _attemptExpirationService = attemptExpirationService;
    }

    public Task ExecuteAsync(AutoSubmitAttemptJobArgs args) =>
        _attemptExpirationService.AutoSubmit(args.AttemptId);
}

[AbpAuthorize]
public class AttemptAppService : TOEICAppServiceBase, IAttemptAppService, IAttemptExpirationService
{
    private readonly IRepository<ToeicExamSession, long> _sessions;
    private readonly IRepository<ToeicExamAttempt, long> _attempts;
    private readonly IRepository<ToeicAttemptQuestion, long> _attemptQuestions;
    private readonly IRepository<ToeicAttemptOption, long> _attemptOptions;
    private readonly IRepository<ToeicAttemptAnswer, long> _answers;
    private readonly IRepository<StudentProfile, long> _studentProfiles;
    private readonly IBackgroundJobManager _backgroundJobs;

    public AttemptAppService(
        IRepository<ToeicExamSession, long> sessions,
        IRepository<ToeicExamAttempt, long> attempts,
        IRepository<ToeicAttemptQuestion, long> attemptQuestions,
        IRepository<ToeicAttemptOption, long> attemptOptions,
        IRepository<ToeicAttemptAnswer, long> answers,
        IRepository<StudentProfile, long> studentProfiles,
        IBackgroundJobManager backgroundJobs)
    {
        _sessions = sessions;
        _attempts = attempts;
        _attemptQuestions = attemptQuestions;
        _attemptOptions = attemptOptions;
        _answers = answers;
        _studentProfiles = studentProfiles;
        _backgroundJobs = backgroundJobs;
    }

    private long StudentId => AbpSession.GetUserId();

    private Task<bool> IsStudent() =>
        _studentProfiles.GetAll().AnyAsync(profile => profile.UserId == StudentId);

    public async Task<List<SessionDto>> GetAvailableSessions()
    {
        if (!await IsStudent())
            throw new UserFriendlyException("Tài khoản chưa được liên kết hồ sơ sinh viên.");

        var now = DateTime.Now;
        var sessions = await _sessions.GetAll()
            .Include(s => s.ExamVersion).ThenInclude(v => v.Exam)
            .Where(s => s.Status == ExamSessionStatus.Active && s.StartAt <= now && s.EndAt >= now)
            .OrderBy(s => s.StartAt)
            .ToListAsync();

        return sessions.Select(s => new SessionDto
        {
            Id = s.Id,
            Name = s.SessionName,
            ExamId = s.ExamVersion.ExamId,
            ExamVersionId = s.ExamVersionId,
            ExamCode = s.ExamVersion.Exam.ExamCode,
            ExamTitle = s.ExamVersion.Exam.Title,
            TotalQuestions = s.ExamVersion.TotalQuestions,
            DurationMinutes = s.DurationMinutes,
            StartAt = s.StartAt,
            EndAt = s.EndAt,
            Status = s.Status.ToString()
        }).ToList();
    }

    private async Task<ToeicExamAttempt> OwnAttempt(long attemptId)
    {
        var attempt = await _attempts.GetAll()
            .IgnoreQueryFilters().Include(a => a.Session).ThenInclude(s => s.ExamVersion).ThenInclude(v => v.Exam)
            .FirstOrDefaultAsync(a => a.Id == attemptId && a.StudentUserId == StudentId);
        return attempt ?? throw new UserFriendlyException("Không tìm thấy lượt thi hoặc bạn không có quyền truy cập.");
    }

    public async Task<AttemptDto> Start(StartAttemptInput input)
    {
        if (!await IsStudent())
            throw new UserFriendlyException("Tài khoản chưa được liên kết hồ sơ sinh viên.");

        var existing = await _attempts.GetAll()
            .Include(a => a.Session).ThenInclude(s => s.ExamVersion).ThenInclude(v => v.Exam)
            .FirstOrDefaultAsync(a => a.SessionId == input.SessionId && a.StudentUserId == StudentId);
        if (existing != null)
        {
            if (existing.Status == AttemptStatus.InProgress && existing.DeadlineAt <= DateTime.Now)
                await SubmitInternal(existing, true);
            return MapAttempt(existing);
        }

        var now = DateTime.Now;
        var session = await _sessions.GetAll()
            .Include(s => s.ExamVersion).ThenInclude(v => v.Exam)
            .Include(s => s.ExamVersion).ThenInclude(v => v.Questions).ThenInclude(q => q.Options)
            .FirstOrDefaultAsync(s => s.Id == input.SessionId);

        if (session == null)
            throw new UserFriendlyException("Không tìm thấy ca thi.");
        if (session.Status != ExamSessionStatus.Active)
            throw new UserFriendlyException("Ca thi không ở trạng thái cho phép bắt đầu.");
        if (now < session.StartAt || now > session.EndAt)
            throw new UserFriendlyException("Ca thi chưa mở hoặc đã kết thúc.");
        if (session.ExamVersion.Status != ExamVersionStatus.Published)
            throw new UserFriendlyException("Phiên bản đề chưa được xuất bản.");

        var attempt = new ToeicExamAttempt
        {
            SessionId = session.Id,
            ExamVersionId = session.ExamVersionId,
            StudentUserId = StudentId,
            AttemptNumber = 1,
            StartedAt = now,
            DeadlineAt = CalculateDeadline(now, session.DurationMinutes, session.EndAt),
            Status = AttemptStatus.InProgress
        };

        await _attempts.InsertAsync(attempt);
        await CurrentUnitOfWork.SaveChangesAsync();
        await _backgroundJobs.EnqueueAsync<AutoSubmitAttemptJob, AutoSubmitAttemptJobArgs>(
            new AutoSubmitAttemptJobArgs { AttemptId = attempt.Id },
            delay: attempt.DeadlineAt - now);

        var questions = session.ExamVersion.Questions
            .OrderBy(q => q.DisplayOrder)
            .ThenBy(q => q.QuestionNumber)
            .ToList();
        if (session.ExamVersion.ShuffleQuestions)
            Shuffle(questions);

        var displayQuestionOrder = 1;
        foreach (var question in questions)
        {
            await _attemptQuestions.InsertAsync(new ToeicAttemptQuestion
            {
                AttemptId = attempt.Id,
                ExamVersionId = session.ExamVersionId,
                QuestionId = question.Id,
                DisplayOrder = displayQuestionOrder++
            });

            var shuffled = question.Options
                .OrderBy(o => o.DisplayOrder)
                .ThenBy(o => o.Id)
                .ToList();
            if (session.ExamVersion.ShuffleAnswers)
                Shuffle(shuffled);
            for (var i = 0; i < shuffled.Count; i++)
            {
                await _attemptOptions.InsertAsync(new ToeicAttemptOption
                {
                    AttemptId = attempt.Id,
                    QuestionId = question.Id,
                    OptionId = shuffled[i].Id,
                    DisplayOrder = i + 1,
                    DisplayLabel = ((char)('A' + i)).ToString()
                });
            }
        }

        await CurrentUnitOfWork.SaveChangesAsync();
        return MapAttempt(attempt);
    }

    public static void Shuffle<T>(IList<T> items)
    {
        for (var i = items.Count - 1; i > 0; i--)
        {
            var j = RandomNumberGenerator.GetInt32(i + 1);
            (items[i], items[j]) = (items[j], items[i]);
        }
    }

    public static DateTime CalculateDeadline(DateTime startedAt, int durationMinutes, DateTime sessionEndAt)
    {
        var durationDeadline = startedAt.AddMinutes(durationMinutes);
        return durationDeadline < sessionEndAt ? durationDeadline : sessionEndAt;
    }

    private AttemptDto MapAttempt(ToeicExamAttempt a) => new()
    {
        Id = a.Id,
        SessionId = a.SessionId,
        ExamTitle = a.Session?.ExamVersion?.Exam?.Title,
        Status = a.Status.ToString(),
        StartedAt = a.StartedAt,
        DeadlineAt = a.DeadlineAt,
        SubmittedAt = a.SubmittedAt
    };

    public async Task<AttemptDto> Get(long attemptId)
    {
        var attempt = await OwnAttempt(attemptId);
        if (attempt.Status == AttemptStatus.InProgress && attempt.DeadlineAt <= DateTime.Now)
            await SubmitInternal(attempt, true);
        return MapAttempt(attempt);
    }

    public async Task<List<AttemptHistoryDto>> GetMyAttempts()
    {
        if (!await IsStudent())
            throw new UserFriendlyException("Tài khoản chưa được liên kết hồ sơ sinh viên.");

        var attempts = await _attempts.GetAll()
            .IgnoreQueryFilters().Include(a => a.Session).ThenInclude(s => s.ExamVersion).ThenInclude(v => v.Exam)
            .Where(a => a.StudentUserId == StudentId)
            .OrderByDescending(a => a.StartedAt)
            .ToListAsync();
        var result = new List<AttemptHistoryDto>(attempts.Count);
        foreach (var attempt in attempts)
        {
            var totalQuestions = await _attemptQuestions.GetAll()
                .CountAsync(q => q.AttemptId == attempt.Id);
            var totalAnswered = await _answers.GetAll()
                .CountAsync(a => a.AttemptId == attempt.Id && a.SelectedOptionId.HasValue);
            result.Add(new AttemptHistoryDto
            {
                AttemptId = attempt.Id,
                SessionId = attempt.SessionId,
                SessionName = attempt.Session.SessionName,
                ExamTitle = attempt.Session.ExamVersion.Exam.Title,
                Status = attempt.Status.ToString(),
                StartedAt = attempt.StartedAt,
                SubmittedAt = attempt.SubmittedAt,
                TotalQuestions = totalQuestions,
                TotalCorrect = attempt.TotalCorrect,
                TotalAnswered = totalAnswered,
                RawScore = attempt.RawScore
            });
        }
        return result;
    }

    public async Task<List<AttemptQuestionDto>> GetQuestions(long attemptId)
    {
        var attempt = await OwnAttempt(attemptId);
        if (attempt.Status == AttemptStatus.InProgress && attempt.DeadlineAt <= DateTime.Now)
            await SubmitInternal(attempt, true);
        if (attempt.Status != AttemptStatus.InProgress)
            throw new UserFriendlyException("Lượt thi đã kết thúc.");

        var rows = await _attemptQuestions.GetAll()
            .AsNoTracking()
            .Include(q => q.Question).ThenInclude(q => q.PassageGroup).ThenInclude(g => g.Documents)
            .Where(q => q.AttemptId == attemptId)
            .OrderBy(q => q.DisplayOrder)
            .ToListAsync();

        var options = await _attemptOptions.GetAll()
            .AsNoTracking()
            .Include(o => o.Option)
            .Where(o => o.AttemptId == attemptId)
            .ToListAsync();
        var answers = await _answers.GetAll().AsNoTracking()
            .Where(a => a.AttemptId == attemptId)
            .ToDictionaryAsync(a => a.QuestionId, a => a.SelectedOptionId);

        return rows.Select(q =>
        {
            var group = q.Question.PassageGroup;
            var docs = group?.Documents?.OrderBy(d => d.DisplayOrder).ToList() ?? new List<ToeicPassageDocument>();
            return new AttemptQuestionDto
            {
                Id = q.Id,
                QuestionId = q.QuestionId,
                PartNumber = q.Question.PartNumber,
                QuestionNumber = q.Question.QuestionNumber,
                DisplayOrder = q.DisplayOrder,
                Text = q.Question.QuestionText,
                PlaceholderKey = q.Question.PlaceholderKey,
                PassageGroupId = q.Question.PassageGroupId,
                PassageTitle = docs.Count == 1 ? docs[0].Title : null,
                PassageText = docs.Count == 0 ? null : docs.Count == 1 ? docs[0].Content
                    : string.Join("\n\n", docs.Select(d => string.IsNullOrWhiteSpace(d.Title) ? d.Content : d.Title + "\n" + d.Content)),
                SelectedOptionId = answers.TryGetValue(q.QuestionId, out var selected) ? selected : null,
                Options = options.Where(o => o.QuestionId == q.QuestionId)
                    .OrderBy(o => o.DisplayOrder)
                    .Select(o => new AttemptOptionDto
                    {
                        OptionId = o.OptionId,
                        DisplayOrder = o.DisplayOrder,
                        DisplayLabel = o.DisplayLabel,
                        Content = o.Option.Content
                    }).ToList()
            };
        }).ToList();
    }

    public async Task SaveAnswer(SaveAttemptAnswerInput input)
    {
        var attempt = await OwnAttempt(input.AttemptId);
        if (attempt.Status != AttemptStatus.InProgress)
            throw new UserFriendlyException("Bài làm đã nộp, không thể thay đổi đáp án.");
        if (attempt.DeadlineAt <= DateTime.Now)
        {
            await SubmitInternal(attempt, true);
            throw new UserFriendlyException("Thời gian làm bài đã hết.");
        }

        var valid = input.OptionId == null || await _attemptOptions.GetAll().AnyAsync(o =>
            o.AttemptId == input.AttemptId &&
            o.QuestionId == input.QuestionId &&
            o.OptionId == input.OptionId);
        if (!valid)
            throw new UserFriendlyException("Lựa chọn không thuộc câu hỏi hoặc lượt thi này.");

        var answer = await _answers.GetAll()
            .FirstOrDefaultAsync(a => a.AttemptId == input.AttemptId && a.QuestionId == input.QuestionId);
        if (answer == null)
        {
            await _answers.InsertAsync(new ToeicAttemptAnswer
            {
                AttemptId = input.AttemptId,
                QuestionId = input.QuestionId,
                SelectedOptionId = input.OptionId,
                AnsweredAt = DateTime.Now
            });
        }
        else
        {
            answer.SelectedOptionId = input.OptionId;
            answer.AnsweredAt = DateTime.Now;
        }
        await CurrentUnitOfWork.SaveChangesAsync();
    }

    public async Task<HintDto> GetHint(long attemptId, long questionId)
    {
        var attempt = await OwnAttempt(attemptId);
        if (attempt.Status != AttemptStatus.InProgress)
            throw new UserFriendlyException("Lượt thi đã kết thúc.");
        if (attempt.DeadlineAt <= DateTime.Now)
        {
            await SubmitInternal(attempt, true);
            throw new UserFriendlyException("Thời gian làm bài đã hết.");
        }

        var belongs = await _attemptQuestions.GetAll()
            .Include(q => q.Question)
            .FirstOrDefaultAsync(q => q.AttemptId == attemptId && q.QuestionId == questionId);
        if (belongs == null)
            throw new UserFriendlyException("Câu hỏi không thuộc lượt thi này.");

        var hint = belongs.Question.HintText;
        return new HintDto
        {
            HasHint = !string.IsNullOrWhiteSpace(hint),
            HintText = string.IsNullOrWhiteSpace(hint) ? null : hint
        };
    }

    private async Task SubmitInternal(ToeicExamAttempt attempt, bool auto)
    {
        if (attempt.Status != AttemptStatus.InProgress)
            return;

        var rows = await _answers.GetAll()
            .Include(a => a.Question).ThenInclude(q => q.AnswerKey)
            .Where(a => a.AttemptId == attempt.Id)
            .ToListAsync();

        var questionCount = await _attemptQuestions.GetAll()
            .CountAsync(q => q.AttemptId == attempt.Id);

        foreach (var answer in rows)
        {
            answer.IsCorrect = answer.SelectedOptionId.HasValue &&
                               answer.Question.AnswerKey != null &&
                               answer.Question.AnswerKey.CorrectOptionId == answer.SelectedOptionId.Value;
        }

        var totalCorrect = rows.Count(a => a.IsCorrect == true);
        var totalAnswered = rows.Count(a => a.SelectedOptionId.HasValue);
        var totalIncorrect = totalAnswered - totalCorrect;
        var totalUnanswered = questionCount - totalAnswered;

        attempt.Status = auto ? AttemptStatus.AutoSubmitted : AttemptStatus.Submitted;
        attempt.SubmittedAt = DateTime.Now;
        attempt.TotalCorrect = totalCorrect;
        attempt.TotalIncorrect = totalIncorrect;
        attempt.TotalUnanswered = totalUnanswered;
        attempt.RawScore = totalCorrect;
        await CurrentUnitOfWork.SaveChangesAsync();
    }

    public async Task<AttemptResultDto> Submit(SubmitAttemptInput input)
    {
        var attempt = await OwnAttempt(input.AttemptId);
        await SubmitInternal(attempt, attempt.DeadlineAt <= DateTime.Now);
        return await BuildResult(attempt);
    }

    public async Task<AttemptResultDto> GetResult(long attemptId)
    {
        var attempt = await OwnAttempt(attemptId);
        if (attempt.Status == AttemptStatus.InProgress)
        {
            if (attempt.DeadlineAt <= DateTime.Now)
                await SubmitInternal(attempt, true);
            else
                throw new UserFriendlyException("Bài làm chưa được nộp.");
        }
        return await BuildResult(attempt);
    }

    private async Task<AttemptResultDto> BuildResult(ToeicExamAttempt attempt)
    {
        var questionCount = await _attemptQuestions.GetAll()
            .CountAsync(q => q.AttemptId == attempt.Id);
        var answered = await _answers.GetAll()
            .CountAsync(a => a.AttemptId == attempt.Id && a.SelectedOptionId.HasValue);

        return new AttemptResultDto
        {
            AttemptId = attempt.Id,
            Status = attempt.Status.ToString(),
            TotalQuestions = questionCount,
            TotalAnswered = answered,
            TotalCorrect = attempt.TotalCorrect,
            TotalIncorrect = attempt.TotalIncorrect,
            TotalUnanswered = attempt.TotalUnanswered,
            RawScore = attempt.RawScore,
            IsDemo = false
        };
    }

    [UnitOfWork]
    async Task IAttemptExpirationService.AutoSubmit(long attemptId)
    {
        var attempt = await _attempts.GetAll()
            .FirstOrDefaultAsync(a => a.Id == attemptId);
        if (attempt != null && attempt.Status == AttemptStatus.InProgress &&
            attempt.DeadlineAt <= DateTime.Now)
            await SubmitInternal(attempt, true);
    }
}
