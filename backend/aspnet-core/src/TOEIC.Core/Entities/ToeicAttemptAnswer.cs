using Abp.Domain.Entities;
using System;

namespace TOEIC.Entities;

/// <summary>
/// Đáp án sinh viên chọn cho một câu trong một lượt thi. Mỗi cặp (bài làm, câu) có tối đa một dòng.
/// IsCorrect NULL cho tới khi chấm điểm.
/// </summary>
public class ToeicAttemptAnswer : Entity<long>
{
    public long AttemptId { get; set; }

    public long QuestionId { get; set; }

    /// <summary>NULL = chưa trả lời.</summary>
    public long? SelectedOptionId { get; set; }

    public DateTime? AnsweredAt { get; set; }

    public bool? IsCorrect { get; set; }

    public virtual ToeicExamAttempt Attempt { get; set; }
    public virtual ToeicQuestion Question { get; set; }
}
