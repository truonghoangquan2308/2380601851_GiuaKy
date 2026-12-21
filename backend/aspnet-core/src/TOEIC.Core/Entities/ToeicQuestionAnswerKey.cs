using Abp.Domain.Entities;

namespace TOEIC.Entities;

/// <summary>
/// Đáp án đúng của câu hỏi (1-1). KHÔNG được trả về cho API sinh viên khi đang thi.
/// </summary>
public class ToeicQuestionAnswerKey : Entity<long>
{
    public long QuestionId { get; set; }

    public long CorrectOptionId { get; set; }

    public virtual ToeicQuestion Question { get; set; }
    public virtual ToeicQuestionOption CorrectOption { get; set; }
}
