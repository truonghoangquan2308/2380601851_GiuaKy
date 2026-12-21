using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using System;
using System.Collections.Generic;

namespace TOEIC.Entities;

/// <summary>
/// Ca thi: gắn với đúng một phiên bản đề và khoảng thời gian mở.
/// </summary>
public class ToeicExamSession : Entity<long>, ICreationAudited
{
    public long ExamVersionId { get; set; }

    public string SessionName { get; set; }

    public DateTime StartAt { get; set; }

    public DateTime EndAt { get; set; }

    public int DurationMinutes { get; set; }

    public ExamSessionStatus Status { get; set; }

    public DateTime CreationTime { get; set; }
    public long? CreatorUserId { get; set; }

    public virtual ToeicExamVersion ExamVersion { get; set; }
    public virtual ICollection<ToeicExamAttempt> Attempts { get; set; } = new HashSet<ToeicExamAttempt>();
}
