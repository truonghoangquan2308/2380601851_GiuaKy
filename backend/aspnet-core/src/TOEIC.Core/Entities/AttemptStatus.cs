namespace TOEIC.Entities;

/// <summary>
/// Trạng thái bài làm. Sau khi khác InProgress, bài làm bị khóa (không sửa đáp án).
/// </summary>
public enum AttemptStatus
{
    InProgress = 0,
    Submitted = 1,
    AutoSubmitted = 2
}
