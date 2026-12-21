using Abp.Domain.Entities;

namespace TOEIC.Entities;

/// <summary>
/// Thứ tự và nhãn hiển thị của lựa chọn trong một lượt thi (hoán vị đáp án).
/// OptionId là ID gốc ổn định; DisplayLabel là nhãn A-D sau khi hoán vị.
/// </summary>
public class ToeicAttemptOption : Entity<long>
{
    public long AttemptId { get; set; }

    public long QuestionId { get; set; }

    public long OptionId { get; set; }

    public int DisplayOrder { get; set; }

    /// <summary>Nhãn hiển thị A/B/C/D trong lượt thi này.</summary>
    public string DisplayLabel { get; set; }

    public virtual ToeicExamAttempt Attempt { get; set; }
    public virtual ToeicQuestionOption Option { get; set; }
}
