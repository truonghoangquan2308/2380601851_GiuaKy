using System.Collections.Generic;

namespace TOEIC.Web.Models.Dashboard;

/// <summary>
/// DỮ LIỆU MẪU (MOCK) lấy từ frame Figma "02 · Tổng quan".
/// Backend chưa có app service thống kê/đề thi/ca thi. Khi có API, thay <see cref="Create"/>
/// bằng lời gọi app service và giữ nguyên view. Xem docs/FIGMA-IMPLEMENTATION-MAP.md mục "API còn thiếu".
/// </summary>
public class DashboardViewModel
{
    public bool IsMock { get; set; }
    public int TotalExams { get; set; }
    public int PublishedExams { get; set; }
    public int TotalAttempts { get; set; }
    public int AverageScore { get; set; }
    public int ActiveSessions { get; set; }
    public int DraftExams { get; set; }
    public List<DashboardItem> RecentExams { get; set; } = new();
    public List<DashboardItem> ActiveSessionItems { get; set; } = new();

    public static DashboardViewModel Create() => new()
    {
        IsMock = true,
        TotalExams = 24, PublishedExams = 18, TotalAttempts = 1248, AverageScore = 342,
        ActiveSessions = 2, DraftExams = 4,
        RecentExams =
        {
            new("TOEIC Reading · Đề luyện tập 07", "Hôm nay · 100 câu", "Bản nháp", "neutral"),
            new("TOEIC Reading · Đề luyện tập 06", "18/12/2026 · 100 câu", "Đã xuất bản", "info"),
            new("TOEIC Reading · Đề mô phỏng 02", "16/12/2026 · 100 câu", "Đã xuất bản", "info"),
        },
        ActiveSessionItems =
        {
            new("Ca sáng · Đề luyện tập 06", "21/12/2026 · 08:00 – 10:00", "Đang hoạt động", "success"),
            new("Ca chiều · Đề mô phỏng 02", "21/12/2026 · 13:30 – 15:30", "Đang hoạt động", "success"),
        },
    };
}

public record DashboardItem(string Title, string Meta, string StatusText, string StatusKind);
