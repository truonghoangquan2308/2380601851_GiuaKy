using Abp.Domain.Entities;

namespace TOEIC.Entities;

/// <summary>
/// Thứ tự câu hỏi thực tế hiển thị trong một lượt thi (hoán vị câu hỏi).
/// </summary>
public class ToeicAttemptQuestion : Entity<long>
{
    public long AttemptId { get; set; }

    /// <summary>Sao chép từ bài làm; FK kép đảm bảo câu hỏi thuộc đúng phiên bản đề.</summary>
    public long ExamVersionId { get; set; }

    public long QuestionId { get; set; }

    public int DisplayOrder { get; set; }

    public virtual ToeicExamAttempt Attempt { get; set; }
    public virtual ToeicQuestion Question { get; set; }
}
