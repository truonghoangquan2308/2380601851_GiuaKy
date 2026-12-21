using Abp.Domain.Entities;
using System;
using System.Collections.Generic;
using TOEIC.Authorization.Users;

namespace TOEIC.Entities;

/// <summary>
/// Bài làm của sinh viên trong một ca thi. ExamVersionId sao chép từ ca thi để ràng buộc toàn vẹn.
/// </summary>
public class ToeicExamAttempt : Entity<long>
{
    public long SessionId { get; set; }

    /// <summary>Sao chép từ ca thi; FK kép đảm bảo khớp với ca thi.</summary>
    public long ExamVersionId { get; set; }

    public long StudentUserId { get; set; }

    public int AttemptNumber { get; set; }

    public DateTime StartedAt { get; set; }

    public DateTime DeadlineAt { get; set; }

    public DateTime? SubmittedAt { get; set; }

    public AttemptStatus Status { get; set; }

    public int TotalCorrect { get; set; }

    public int TotalIncorrect { get; set; }

    public int TotalUnanswered { get; set; }

    /// <summary>Điểm thô = số câu đúng. Không quy đổi sang thang điểm TOEIC.</summary>
    public decimal RawScore { get; set; }

    public virtual ToeicExamSession Session { get; set; }
    public virtual ToeicExamVersion ExamVersion { get; set; }
    public virtual User StudentUser { get; set; }
    public virtual ICollection<ToeicAttemptQuestion> Questions { get; set; } = new HashSet<ToeicAttemptQuestion>();
    public virtual ICollection<ToeicAttemptOption> Options { get; set; } = new HashSet<ToeicAttemptOption>();
    public virtual ICollection<ToeicAttemptAnswer> Answers { get; set; } = new HashSet<ToeicAttemptAnswer>();
}
