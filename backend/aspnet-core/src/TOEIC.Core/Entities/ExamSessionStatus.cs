namespace TOEIC.Entities;

/// <summary>
/// Trạng thái ca thi. Chỉ ca Active mới cho sinh viên bắt đầu làm bài.
/// </summary>
public enum ExamSessionStatus
{
    Draft = 0,
    Scheduled = 1,
    Active = 2,
    Closed = 3
}
