using Abp.Domain.Entities;

namespace TOEIC.Entities;

/// <summary>
/// Lựa chọn A/B/C/D của câu hỏi. ID ổn định; nhãn A/B/C/D chỉ là nhãn hiển thị gốc.
/// </summary>
public class ToeicQuestionOption : Entity<long>
{
    public long QuestionId { get; set; }

    /// <summary>A, B, C hoặc D.</summary>
    public string OptionCode { get; set; }

    public string Content { get; set; }

    public string ImagePath { get; set; }

    public int DisplayOrder { get; set; }

    public virtual ToeicQuestion Question { get; set; }
}
