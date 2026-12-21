using Abp.Domain.Entities;
using System.Collections.Generic;

namespace TOEIC.Entities;

/// <summary>
/// Nhóm bài đọc dùng chung cho nhiều câu hỏi (Part 6, Part 7).
/// </summary>
public class ToeicPassageGroup : Entity<long>
{
    public long ExamVersionId { get; set; }

    /// <summary>5, 6 hoặc 7.</summary>
    public int PartNumber { get; set; }

    /// <summary>Số thứ tự nhóm trong Part, ví dụ 131-134 là nhóm 1 của Part 6.</summary>
    public int GroupNumber { get; set; }

    public string Title { get; set; }

    public string Instructions { get; set; }

    public int DisplayOrder { get; set; }

    public virtual ToeicExamVersion ExamVersion { get; set; }
    public virtual ICollection<ToeicPassageDocument> Documents { get; set; } = new HashSet<ToeicPassageDocument>();
    public virtual ICollection<ToeicQuestion> Questions { get; set; } = new HashSet<ToeicQuestion>();
}
