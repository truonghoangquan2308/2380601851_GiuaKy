using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using System;
using System.Collections.Generic;

namespace TOEIC.Entities;

/// <summary>
/// Đề thi TOEIC Reading (mức khái niệm). Một đề có nhiều phiên bản.
/// </summary>
public class ToeicExam : Entity<long>, IFullAudited
{
    /// <summary>Mã đề, ví dụ READING_V05. Duy nhất với các đề chưa xóa mềm.</summary>
    public string ExamCode { get; set; }

    public string Title { get; set; }

    public string Description { get; set; }

    public DateTime CreationTime { get; set; }
    public long? CreatorUserId { get; set; }
    public DateTime? LastModificationTime { get; set; }
    public long? LastModifierUserId { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletionTime { get; set; }
    public long? DeleterUserId { get; set; }

    public virtual ICollection<ToeicExamVersion> Versions { get; set; } = new HashSet<ToeicExamVersion>();
}
