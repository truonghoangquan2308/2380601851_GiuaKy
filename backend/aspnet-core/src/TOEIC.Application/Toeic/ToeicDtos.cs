using System;
using System.Collections.Generic;

namespace TOEIC.Toeic;

public class ExamListItemDto
{
    public long Id { get; set; }
    public long VersionId { get; set; }
    public string Code { get; set; }
    public string Title { get; set; }
    public int Part5 { get; set; }
    public int Part6 { get; set; }
    public int Part7 { get; set; }
    public int TotalQuestions { get; set; }
    public int DurationMinutes { get; set; }
    public DateTime CreationTime { get; set; }
    /// <summary>Draft | Published | Archived</summary>
    public string Status { get; set; }
}

public class ExamCountsDto { public int All { get; set; } public int Published { get; set; } public int Draft { get; set; } public int Archived { get; set; } }

public class GetExamsInput
{
    public string Keyword { get; set; }
    public string Status { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 8;
}

public class ExamListOutput
{
    public List<ExamListItemDto> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public ExamCountsDto Counts { get; set; } = new();
}

public class OptionDto { public long Id { get; set; } public string Code { get; set; } public string Content { get; set; } public bool IsCorrect { get; set; } }

public class PassageDocumentDto { public string Type { get; set; } public string Title { get; set; } public string Content { get; set; } }

public class PassageGroupDto
{
    public int GroupNumber { get; set; }
    public int FirstQuestion { get; set; }
    public int LastQuestion { get; set; }
    public List<PassageDocumentDto> Documents { get; set; } = new();
}

public class QuestionDto
{
    public long Id { get; set; }
    public int PartNumber { get; set; }
    public int Number { get; set; }
    public string Text { get; set; }
    public string Hint { get; set; }
    public string Tag { get; set; }
    public int? GroupNumber { get; set; }
    public List<OptionDto> Options { get; set; } = new();
}

public class ExamDetailDto
{
    public long Id { get; set; }
    public long VersionId { get; set; }
    public string Code { get; set; }
    public string Title { get; set; }
    public string Status { get; set; }
    public int TotalQuestions { get; set; }
    public int DurationMinutes { get; set; }
    public bool ShuffleQuestions { get; set; }
    public bool ShuffleAnswers { get; set; }
    public List<QuestionDto> Questions { get; set; } = new();
    public List<PassageGroupDto> Groups { get; set; } = new();
}

public class UpdateQuestionInput
{
    public long QuestionId { get; set; }
    public string Text { get; set; }
    public string Hint { get; set; }
    public string CorrectCode { get; set; }
    public Dictionary<string, string> Options { get; set; } = new();
}

public class UpdateShuffleInput { public long ExamId { get; set; } public bool ShuffleQuestions { get; set; } public bool ShuffleAnswers { get; set; } }

public class ImportErrorDto { public int Number { get; set; } public int Part { get; set; } public string Message { get; set; } }

public class ImportResultDto
{
    public bool Ok { get; set; }
    public string FileName { get; set; }
    public long FileSize { get; set; }
    public int Total { get; set; }
    public int Part5 { get; set; }
    public int Part6 { get; set; }
    public int Part7 { get; set; }
    public List<ImportErrorDto> Errors { get; set; } = new();
    public long? ExamId { get; set; }
    public string ExamCode { get; set; }
}

public class SessionDto
{
    public long Id { get; set; }
    public string Name { get; set; }
    public long ExamId { get; set; }
    public long ExamVersionId { get; set; }
    public string ExamCode { get; set; }
    public string ExamTitle { get; set; }
    public int TotalQuestions { get; set; }
    public int DurationMinutes { get; set; }
    public DateTime StartAt { get; set; }
    public DateTime EndAt { get; set; }
    /// <summary>Draft | Scheduled | Active | Closed</summary>
    public string Status { get; set; }
}

public class SaveSessionInput
{
    public long? Id { get; set; }
    public string Name { get; set; }
    public long ExamId { get; set; }
    public DateTime StartAt { get; set; }
    public DateTime EndAt { get; set; }
    public int DurationMinutes { get; set; }
}

public class ExamOptionDto { public long Id { get; set; } public string Code { get; set; } public string Title { get; set; } public int TotalQuestions { get; set; } public int DurationMinutes { get; set; } }

public class NamedItemDto { public string Title { get; set; } public string Meta { get; set; } public string StatusText { get; set; } public string StatusKind { get; set; } public long Id { get; set; } }

public class DailyPointDto { public string Label { get; set; } public int Count { get; set; } }
public class BucketDto { public string Label { get; set; } public int Count { get; set; } }

public class DashboardDto
{
    public int TotalExams { get; set; }
    public int PublishedExams { get; set; }
    public int DraftExams { get; set; }
    public int ActiveSessions { get; set; }
    public int TotalAttempts { get; set; }
    public int AverageScore { get; set; }
    public List<DailyPointDto> Daily { get; set; } = new();
    public List<BucketDto> Buckets { get; set; } = new();
    public List<NamedItemDto> RecentExams { get; set; } = new();
    public List<NamedItemDto> ActiveSessionItems { get; set; } = new();
}

public class StatsInput { public long? ExamId { get; set; } public long? SessionId { get; set; } public DateTime? From { get; set; } public DateTime? To { get; set; } }

public class WrongQuestionDto { public int Rank { get; set; } public string Code { get; set; } public int Part { get; set; } public string Text { get; set; } public int Answered { get; set; } public int Wrong { get; set; } public double WrongRate { get; set; } }

public class StatsDto
{
    public int TotalAttempts { get; set; }
    public int Completed { get; set; }
    public double CompletionRate { get; set; }
    public int? Average { get; set; }
    public int? Highest { get; set; }
    public int? Lowest { get; set; }
    public List<DailyPointDto> Daily { get; set; } = new();
    public List<BucketDto> Buckets { get; set; } = new();
    public List<WrongQuestionDto> TopWrong { get; set; } = new();
}
