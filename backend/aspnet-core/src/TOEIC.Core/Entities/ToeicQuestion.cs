using Abp.Domain.Entities;
using System.Collections.Generic;

namespace TOEIC.Entities;

/// <summary>
/// Câu hỏi thuộc một phiên bản đề. Part 5: độc lập; Part 6/7: thuộc một PassageGroup.
/// </summary>
public class ToeicQuestion : Entity<long>
{
    public long ExamVersionId { get; set; }

    /// <summary>Bắt buộc với Part 6/7, tùy chọn với Part 5.</summary>
    public long? PassageGroupId { get; set; }

    /// <summary>5, 6 hoặc 7.</summary>
    public int PartNumber { get; set; }

    /// <summary>Số câu trong đề (101..200), duy nhất trong một phiên bản.</summary>
    public int QuestionNumber { get; set; }

    /// <summary>Nội dung câu hỏi (Part 5: câu có chỗ trống; Part 7: câu hỏi). Part 6 có thể NULL.</summary>
    public string QuestionText { get; set; }

    /// <summary>Gợi ý trả lời, lưu riêng khỏi nội dung lựa chọn.</summary>
    public string HintText { get; set; }

    /// <summary>Mã vị trí chỗ trống trong bài đọc Part 6, ví dụ "131".</summary>
    public string PlaceholderKey { get; set; }

    public int DisplayOrder { get; set; }

    public virtual ToeicExamVersion ExamVersion { get; set; }
    public virtual ToeicPassageGroup PassageGroup { get; set; }
    public virtual ICollection<ToeicQuestionOption> Options { get; set; } = new HashSet<ToeicQuestionOption>();
    public virtual ToeicQuestionAnswerKey AnswerKey { get; set; }
}
