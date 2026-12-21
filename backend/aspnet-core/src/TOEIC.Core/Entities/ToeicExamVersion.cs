using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using System;
using System.Collections.Generic;

namespace TOEIC.Entities;

/// <summary>
/// Phiên bản đề thi. Ca thi tham chiếu đúng phiên bản này.
/// </summary>
public class ToeicExamVersion : Entity<long>, ICreationAudited
{
    public long ExamId { get; set; }

    public int VersionNumber { get; set; }

    public ExamVersionStatus Status { get; set; }

    /// <summary>Thời lượng làm bài (phút). Reading chuẩn = 75.</summary>
    public int DurationMinutes { get; set; }

    public int TotalQuestions { get; set; }

    public bool ShuffleQuestions { get; set; }

    public bool ShuffleAnswers { get; set; }

    public DateTime? PublishedAt { get; set; }

    public DateTime CreationTime { get; set; }
    public long? CreatorUserId { get; set; }

    public virtual ToeicExam Exam { get; set; }
    public virtual ICollection<ToeicPassageGroup> PassageGroups { get; set; } = new HashSet<ToeicPassageGroup>();
    public virtual ICollection<ToeicQuestion> Questions { get; set; } = new HashSet<ToeicQuestion>();
    public virtual ICollection<ToeicExamSession> Sessions { get; set; } = new HashSet<ToeicExamSession>();
    public virtual ICollection<ToeicExamImport> Imports { get; set; } = new HashSet<ToeicExamImport>();
}
