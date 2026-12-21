using Abp.Domain.Entities;

namespace TOEIC.Entities;

/// <summary>
/// Một tài liệu trong nhóm bài đọc (email, thông báo, bảng biểu...). Có thể là text và/hoặc ảnh.
/// </summary>
public class ToeicPassageDocument : Entity<long>
{
    public long PassageGroupId { get; set; }

    /// <summary>Loại tài liệu: Email, Notice, Article, Advertisement, Form, Web page...</summary>
    public string DocumentType { get; set; }

    public string Title { get; set; }

    /// <summary>Nội dung văn bản. Có thể NULL nếu tài liệu chỉ là ảnh.</summary>
    public string Content { get; set; }

    /// <summary>Đường dẫn tài nguyên ảnh (không lưu binary trong DB).</summary>
    public string ImagePath { get; set; }

    public int DisplayOrder { get; set; }

    public virtual ToeicPassageGroup PassageGroup { get; set; }
}
