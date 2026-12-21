using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Runtime.Session;
using Abp.UI;
using Microsoft.EntityFrameworkCore;
using TOEIC.Authorization.Roles;
using TOEIC.Entities;

namespace TOEIC.Toeic;

public interface IExamAppService : IApplicationService
{
    Task<ExamListOutput> GetList(GetExamsInput input);
    Task<ExamDetailDto> GetDetail(long examId);
    Task<List<ExamOptionDto>> GetPublishedOptions();
    Task<ImportResultDto> Import(string fileName, byte[] data);
    Task<ImportResultDto> ValidateImport(string fileName, byte[] data);
    Task<ImportResultDto> ConfirmImport(string previewToken, string fileName);
    Task UpdateQuestion(UpdateQuestionInput input);
    Task UpdateShuffle(UpdateShuffleInput input);
    Task Publish(long examId);
    Task Deactivate(long examId);
    Task Delete(long examId);
}

[AbpAuthorize]
public class ExamAppService : TOEICAppServiceBase, IExamAppService
{
    private readonly IRepository<ToeicExam, long> _exams;
    private readonly IRepository<ToeicExamVersion, long> _versions;
    private readonly IRepository<ToeicQuestion, long> _questions;
    private readonly IRepository<ToeicExamSession, long> _sessions;

    public ExamAppService(IRepository<ToeicExam, long> exams, IRepository<ToeicExamVersion, long> versions, IRepository<ToeicQuestion, long> questions, IRepository<ToeicExamSession, long> sessions)
    { _exams = exams; _versions = versions; _questions = questions; _sessions = sessions; }

    static string StatusName(ExamVersionStatus s) => s.ToString();

    // Phiên bản mới nhất của mỗi đề
    private IQueryable<ToeicExamVersion> Latest() =>
        _versions.GetAll().Include(v => v.Exam).Where(v => !v.Exam.IsDeleted &&
            v.VersionNumber == _versions.GetAll().Where(x => x.ExamId == v.ExamId).Max(x => x.VersionNumber));

    public async Task<ExamListOutput> GetList(GetExamsInput input)
    {
        await EnsureLecturerAccessAsync();
        var all = Latest();
        var counts = new ExamCountsDto
        {
            All = await all.CountAsync(),
            Published = await all.CountAsync(v => v.Status == ExamVersionStatus.Published),
            Draft = await all.CountAsync(v => v.Status == ExamVersionStatus.Draft),
            Archived = await all.CountAsync(v => v.Status == ExamVersionStatus.Archived),
        };
        var q = all;
        if (!string.IsNullOrWhiteSpace(input.Status) && Enum.TryParse<ExamVersionStatus>(input.Status, out var st)) q = q.Where(v => v.Status == st);
        if (!string.IsNullOrWhiteSpace(input.Keyword))
        {
            var k = input.Keyword.Trim();
            q = q.Where(v => v.Exam.Title.Contains(k) || v.Exam.ExamCode.Contains(k));
        }
        var total = await q.CountAsync();
        var size = Math.Clamp(input.PageSize, 1, 100);
        var page = Math.Max(1, input.Page);
        var rows = await q.OrderByDescending(v => v.Exam.CreationTime).ThenByDescending(v => v.Id)
            .Skip((page - 1) * size).Take(size)
            .Select(v => new ExamListItemDto
            {
                Id = v.ExamId, VersionId = v.Id, Code = v.Exam.ExamCode, Title = v.Exam.Title,
                TotalQuestions = v.TotalQuestions, DurationMinutes = v.DurationMinutes, CreationTime = v.Exam.CreationTime,
                Status = v.Status.ToString(),
                Part5 = v.Questions.Count(x => x.PartNumber == 5), Part6 = v.Questions.Count(x => x.PartNumber == 6), Part7 = v.Questions.Count(x => x.PartNumber == 7),
            }).ToListAsync();
        return new ExamListOutput { Items = rows, TotalCount = total, Counts = counts };
    }

    public async Task<List<ExamOptionDto>> GetPublishedOptions()
    {
        await EnsureLecturerAccessAsync();
        return await Latest().Where(v => v.Status == ExamVersionStatus.Published).OrderByDescending(v => v.Exam.CreationTime)
            .Select(v => new ExamOptionDto { Id = v.ExamId, Code = v.Exam.ExamCode, Title = v.Exam.Title, TotalQuestions = v.TotalQuestions, DurationMinutes = v.DurationMinutes }).ToListAsync();
    }

    public async Task<ExamDetailDto> GetDetail(long examId)
    {
        await EnsureLecturerAccessAsync();
        var v = await Latest().Where(x => x.ExamId == examId)
            .Include(x => x.PassageGroups).ThenInclude(g => g.Documents)
            .Include(x => x.Questions).ThenInclude(q => q.Options)
            .Include(x => x.Questions).ThenInclude(q => q.AnswerKey)
            .Include(x => x.Questions).ThenInclude(q => q.PassageGroup)
            .AsSplitQuery().FirstOrDefaultAsync();
        if (v == null) throw new UserFriendlyException("Không tìm thấy đề thi.");
        var dto = new ExamDetailDto
        {
            Id = v.ExamId, VersionId = v.Id, Code = v.Exam.ExamCode, Title = v.Exam.Title, Status = v.Status.ToString(),
            TotalQuestions = v.TotalQuestions, DurationMinutes = v.DurationMinutes, ShuffleQuestions = v.ShuffleQuestions, ShuffleAnswers = v.ShuffleAnswers,
        };
        foreach (var g in v.PassageGroups.OrderBy(g => g.PartNumber).ThenBy(g => g.GroupNumber))
        {
            var qs = v.Questions.Where(q => q.PassageGroupId == g.Id).Select(q => q.QuestionNumber).ToList();
            dto.Groups.Add(new PassageGroupDto
            {
                GroupNumber = g.PartNumber * 1000 + g.GroupNumber, FirstQuestion = qs.Min(), LastQuestion = qs.Max(),
                Documents = g.Documents.OrderBy(d => d.DisplayOrder).Select(d => new PassageDocumentDto { Type = d.DocumentType, Title = d.Title, Content = d.Content }).ToList(),
            });
        }
        foreach (var q in v.Questions.OrderBy(q => q.QuestionNumber))
        {
            dto.Questions.Add(new QuestionDto
            {
                Id = q.Id, PartNumber = q.PartNumber, Number = q.QuestionNumber, Text = q.QuestionText, Hint = q.HintText,
                Tag = $"{ToeicDocxParser.TagSet} · Part {q.PartNumber} · Q{q.QuestionNumber:000}",
                GroupNumber = q.PassageGroup == null ? null : q.PassageGroup.PartNumber * 1000 + q.PassageGroup.GroupNumber,
                Options = q.Options.OrderBy(o => o.DisplayOrder).Select(o => new OptionDto { Id = o.Id, Code = o.OptionCode, Content = o.Content, IsCorrect = q.AnswerKey != null && q.AnswerKey.CorrectOptionId == o.Id }).ToList(),
            });
        }
        return dto;
    }

    public async Task<ImportResultDto> Import(string fileName, byte[] data)
    {
        await EnsureLecturerAccessAsync();
        var validated = await ValidateImport(fileName, data);
        if (!validated.Ok) return validated;
        return await ConfirmImport(validated.PreviewToken, fileName);
    }

    public async Task<ImportResultDto> ValidateImport(string fileName, byte[] data)
    {
        await EnsureLecturerAccessAsync();
        var res = new ImportResultDto { FileName = fileName, FileSize = data?.LongLength ?? 0 };
        if (data == null || data.Length == 0) { res.Errors.Add(new ImportErrorDto { Message = "Tệp rỗng." }); return res; }
        if (!(fileName ?? "").EndsWith(".docx", StringComparison.OrdinalIgnoreCase)) { res.Errors.Add(new ImportErrorDto { Message = "Chỉ hỗ trợ định dạng .docx." }); return res; }
        var p = ToeicDocxParser.Parse(data);
        res.Errors = p.Errors;
        res.Part5 = p.Questions.Values.Count(q => q.Part == 5); res.Part6 = p.Questions.Values.Count(q => q.Part == 6); res.Part7 = p.Questions.Values.Count(q => q.Part == 7);
        res.Total = p.Questions.Count;

        var code = string.IsNullOrWhiteSpace(p.Code) ? null : p.Code.Trim();
        if (code != null && await _exams.GetAll().AnyAsync(e => e.ExamCode == code))
            res.Errors.Add(new ImportErrorDto { Message = $"Mã đề {code} đã tồn tại." });
        if (res.Errors.Count > 0) return res; // sai định dạng: hủy toàn bộ, không lưu gì

        var hash = Convert.ToHexString(SHA256.HashData(data)).ToLowerInvariant();
        var importDir = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "App_Data", "imports");
        System.IO.Directory.CreateDirectory(importDir);
        await System.IO.File.WriteAllBytesAsync(System.IO.Path.Combine(importDir, hash + ".docx"), data);
        res.PreviewToken = hash;
        res.Preview = BuildPreview(p);
        res.Ok = true;
        return res;
    }

    public async Task<ImportResultDto> ConfirmImport(string previewToken, string fileName)
    {
        await EnsureLecturerAccessAsync();
        var res = new ImportResultDto { FileName = fileName };
        if (string.IsNullOrWhiteSpace(previewToken) || previewToken.Length != 64)
        {
            res.Errors.Add(new ImportErrorDto { Message = "Phiên xem trước không hợp lệ." });
            return res;
        }

        var importDir = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "App_Data", "imports");
        var path = System.IO.Path.Combine(importDir, previewToken + ".docx");
        if (!System.IO.File.Exists(path))
        {
            res.Errors.Add(new ImportErrorDto { Message = "Không tìm thấy file DOCX gốc của phiên xem trước." });
            return res;
        }
        var data = await System.IO.File.ReadAllBytesAsync(path);
        var hash = Convert.ToHexString(SHA256.HashData(data)).ToLowerInvariant();
        if (!hash.Equals(previewToken, StringComparison.OrdinalIgnoreCase))
        {
            res.Errors.Add(new ImportErrorDto { Message = "File gốc đã thay đổi hoặc không khớp phiên xem trước." });
            return res;
        }

        var p = ToeicDocxParser.Parse(data);
        res.Errors = p.Errors;
        res.Part5 = p.Questions.Values.Count(q => q.Part == 5); res.Part6 = p.Questions.Values.Count(q => q.Part == 6); res.Part7 = p.Questions.Values.Count(q => q.Part == 7);
        res.Total = p.Questions.Count;
        if (res.Errors.Count > 0) return res;

        var code = string.IsNullOrWhiteSpace(p.Code) ? null : p.Code.Trim();
        if (code != null && await _exams.GetAll().AnyAsync(e => e.ExamCode == code))
        {
            res.Errors.Add(new ImportErrorDto { Message = $"Mã đề {code} đã tồn tại." });
            return res;
        }

        if (code == null)
        {
            var codes = await _exams.GetAll().IgnoreQueryFilters().Select(e => e.ExamCode).ToListAsync();
            int max = codes.Select(c => Regex.Match(c, @"^TR-(\d+)$")).Where(m => m.Success).Select(m => int.Parse(m.Groups[1].Value)).DefaultIfEmpty(0).Max();
            code = $"TR-{max + 1:000}";
        }
        var title = string.IsNullOrWhiteSpace(p.Title) ? System.IO.Path.GetFileNameWithoutExtension(fileName) : p.Title.Trim();
        var version = new ToeicExamVersion
        {
            VersionNumber = 1, Status = ExamVersionStatus.Draft, DurationMinutes = p.Duration ?? 75, TotalQuestions = p.Questions.Count,
            ShuffleQuestions = p.ShuffleQ, ShuffleAnswers = p.ShuffleA,
        };
        var exam = new ToeicExam { ExamCode = code, Title = title, Versions = { version } };

        var groups = new Dictionary<string, ToeicPassageGroup>();
        int order = 0;
        foreach (var g in p.Groups.Values.OrderBy(g => g.Part).ThenBy(g => g.Key))
        {
            var used = p.Questions.Values.Any(q => q.Part == g.Part && q.GroupKey == g.Key);
            if (!used) continue;
            var pg = new ToeicPassageGroup { PartNumber = g.Part, GroupNumber = int.Parse(Regex.Match(g.Key, @"\d+").Value), DisplayOrder = ++order, ExamVersion = version };
            if (g.Part == 6) pg.Documents.Add(new ToeicPassageDocument { DocumentType = "Passage", Title = $"Đoạn văn {g.Key[1..]}", Content = g.Passage, DisplayOrder = 1 });
            else foreach (var d in g.Docs.Values.Where(d => !string.IsNullOrWhiteSpace(d.Content)))
                pg.Documents.Add(new ToeicPassageDocument { DocumentType = d.Type ?? "Document", Title = d.Title, Content = d.Content, DisplayOrder = d.Index });
            groups[g.Part + ":" + g.Key] = pg; version.PassageGroups.Add(pg);
        }
        foreach (var q in p.Questions.Values.OrderBy(q => q.Number))
        {
            var tq = new ToeicQuestion
            {
                ExamVersion = version, PartNumber = q.Part, QuestionNumber = q.Number, DisplayOrder = q.Number,
                QuestionText = q.Part == 6 && string.IsNullOrWhiteSpace(q.Text) ? $"Chọn từ thích hợp cho chỗ trống ({q.Number})." : q.Text,
                HintText = string.IsNullOrWhiteSpace(q.Hint) ? null : q.Hint,
                PlaceholderKey = q.Part == 6 ? q.Number.ToString() : null,
                PassageGroup = q.Part == 5 ? null : groups[q.Part + ":" + q.GroupKey],
            };
            ToeicQuestionOption correct = null; int o = 0;
            foreach (var code2 in new[] { "A", "B", "C", "D" })
            {
                var opt = new ToeicQuestionOption { Question = tq, OptionCode = code2, Content = q.Options[code2], DisplayOrder = ++o };
                tq.Options.Add(opt);
                if (code2 == q.Answer) correct = opt;
            }
            tq.AnswerKey = new ToeicQuestionAnswerKey { Question = tq, CorrectOption = correct };
            version.Questions.Add(tq);
        }
        version.Imports.Add(new ToeicExamImport
        {
            OriginalFileName = System.IO.Path.GetFileName(fileName), FileHash = Convert.ToHexString(SHA256.HashData(data)).ToLowerInvariant(),
            ImportedByUserId = AbpSession.GetUserId(), ImportedAt = DateTime.Now, ParserVersion = ToeicDocxParser.ParserVersion,
        });
        res.ExamId = await _exams.InsertAndGetIdAsync(exam);
        res.ExamCode = code; res.Ok = true;
        return res;
    }

    private static ExamDetailDto BuildPreview(ToeicDocxParser.Parsed p)
    {
        var preview = new ExamDetailDto
        {
            Code = p.Code,
            Title = p.Title,
            Status = "Draft",
            TotalQuestions = p.Questions.Count,
            DurationMinutes = p.Duration ?? 75,
            ShuffleQuestions = p.ShuffleQ,
            ShuffleAnswers = p.ShuffleA,
        };
        foreach (var g in p.Groups.Values.OrderBy(g => g.Part).ThenBy(g => g.Key))
        {
            var qs = p.Questions.Values.Where(q => q.Part == g.Part && q.GroupKey == g.Key).ToList();
            if (qs.Count == 0) continue;
            preview.Groups.Add(new PassageGroupDto
            {
                GroupNumber = g.Part * 1000 + int.Parse(Regex.Match(g.Key, @"\d+").Value),
                FirstQuestion = qs.Min(q => q.Number),
                LastQuestion = qs.Max(q => q.Number),
                Documents = g.Part == 6
                    ? new List<PassageDocumentDto> { new() { Type = "Passage", Title = $"Đoạn văn {g.Key[1..]}", Content = g.Passage } }
                    : g.Docs.Values.Where(d => !string.IsNullOrWhiteSpace(d.Content)).Select(d => new PassageDocumentDto { Type = d.Type ?? "Document", Title = d.Title, Content = d.Content }).ToList()
            });
        }
        foreach (var q in p.Questions.Values.OrderBy(q => q.Number))
        {
            preview.Questions.Add(new QuestionDto
            {
                PartNumber = q.Part,
                Number = q.Number,
                Text = q.Text,
                Hint = q.Hint,
                Tag = $"{ToeicDocxParser.TagSet} · Part {q.Part} · Q{q.Number:000}",
                GroupNumber = q.Part == 5 ? null : q.Part * 1000 + int.Parse(Regex.Match(q.GroupKey ?? "", @"\d+").Value),
                Options = new[] { "A", "B", "C", "D" }.Select(code => new OptionDto
                {
                    Code = code,
                    Content = q.Options.TryGetValue(code, out var content) ? content : null,
                    IsCorrect = q.Answer == code
                }).ToList()
            });
        }
        return preview;
    }

    private async Task<ToeicExamVersion> LatestVersionForUpdate(long examId)
    {
        var id = await Latest().Where(v => v.ExamId == examId).Select(v => v.Id).FirstOrDefaultAsync();
        if (id == 0) throw new UserFriendlyException("Không tìm thấy đề thi.");
        return await _versions.GetAll().Include(v => v.Exam).FirstAsync(v => v.Id == id);
    }

    public async Task UpdateShuffle(UpdateShuffleInput input)
    {
        await EnsureLecturerAccessAsync();
        var v = await LatestVersionForUpdate(input.ExamId);
        if (v.Status != ExamVersionStatus.Draft) throw new UserFriendlyException("Chỉ chỉnh được đề ở trạng thái bản nháp.");
        v.ShuffleQuestions = input.ShuffleQuestions; v.ShuffleAnswers = input.ShuffleAnswers;
    }

    public async Task UpdateQuestion(UpdateQuestionInput input)
    {
        await EnsureLecturerAccessAsync();
        var q = await _questions.GetAll().Include(x => x.ExamVersion).Include(x => x.Options).Include(x => x.AnswerKey).FirstOrDefaultAsync(x => x.Id == input.QuestionId)
            ?? throw new UserFriendlyException("Không tìm thấy câu hỏi.");
        if (q.ExamVersion.Status != ExamVersionStatus.Draft) throw new UserFriendlyException("Chỉ chỉnh được đề ở trạng thái bản nháp.");
        if (q.PartNumber != 6 && string.IsNullOrWhiteSpace(input.Text)) throw new UserFriendlyException("Nội dung câu hỏi không được để trống.");
        if ((input.Text?.Length ?? 0) > 2000 || (input.Hint?.Length ?? 0) > 2000) throw new UserFriendlyException("Nội dung quá dài (tối đa 2000 ký tự).");
        foreach (var code in new[] { "A", "B", "C", "D" })
        {
            if (!input.Options.TryGetValue(code, out var v) || string.IsNullOrWhiteSpace(v)) throw new UserFriendlyException($"Lựa chọn {code} không được để trống.");
            if (v.Length > 1000) throw new UserFriendlyException($"Lựa chọn {code} quá dài (tối đa 1000 ký tự).");
        }
        var correct = q.Options.FirstOrDefault(o => o.OptionCode == input.CorrectCode) ?? throw new UserFriendlyException("Chưa chọn đáp án đúng.");
        q.QuestionText = input.Text?.Trim(); q.HintText = string.IsNullOrWhiteSpace(input.Hint) ? null : input.Hint.Trim();
        foreach (var o in q.Options) o.Content = input.Options[o.OptionCode].Trim();
        q.AnswerKey.CorrectOptionId = correct.Id;
    }

    public async Task Publish(long examId)
    {
        await EnsureLecturerAccessAsync();
        var v = await LatestVersionForUpdate(examId);
        if (v.Status != ExamVersionStatus.Draft) throw new UserFriendlyException("Chỉ xuất bản được đề ở trạng thái bản nháp.");
        v.Status = ExamVersionStatus.Published; v.PublishedAt = DateTime.Now;
    }

    public async Task Deactivate(long examId)
    {
        await EnsureLecturerAccessAsync();
        var v = await LatestVersionForUpdate(examId);
        if (v.Status != ExamVersionStatus.Published) throw new UserFriendlyException("Chỉ ngừng được đề đang xuất bản.");
        if (await _versions.GetAll().Where(x => x.Id == v.Id).SelectMany(x => x.Sessions).AnyAsync(s => s.Status == ExamSessionStatus.Active || s.Status == ExamSessionStatus.Scheduled))
            throw new UserFriendlyException("Đề đang được dùng trong ca thi đang hoạt động. Hãy ngừng ca thi trước.");
        v.Status = ExamVersionStatus.Archived;
    }

    /// <summary>Xóa mềm đề (ẩn khỏi danh sách). Ca thi và kết quả đã làm được giữ nguyên; chỉ chặn khi còn ca thi đang hoạt động.</summary>
    public async Task Delete(long examId)
    {
        await EnsureLecturerAccessAsync();
        var exam = await _exams.FirstOrDefaultAsync(examId) ?? throw new UserFriendlyException("Không tìm thấy đề thi.");
        var sessions = await _sessions.GetAll().Where(s => s.ExamVersion.ExamId == examId).ToListAsync();
        if (sessions.Any(s => s.Status == ExamSessionStatus.Active || s.Status == ExamSessionStatus.Scheduled))
            throw new UserFriendlyException("Đề đang có ca thi hoạt động. Hãy ngừng ca thi trước khi xóa đề.");
        await _exams.DeleteAsync(exam);
    }
}
