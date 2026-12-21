namespace TOEIC.Entities;

/// <summary>
/// Trạng thái phiên bản đề thi. Lưu dạng chuỗi trong DB (Draft/Published/Archived).
/// </summary>
public enum ExamVersionStatus
{
    /// <summary>Bản nháp - được phép chỉnh sửa.</summary>
    Draft = 0,

    /// <summary>Đã xuất bản - không sửa trực tiếp nếu đã có bài làm.</summary>
    Published = 1,

    /// <summary>Đã lưu trữ - không dùng cho ca thi mới.</summary>
    Archived = 2
}
