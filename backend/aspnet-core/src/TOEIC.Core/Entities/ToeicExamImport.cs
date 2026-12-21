using Abp.Domain.Entities;
using System;
using TOEIC.Authorization.Users;

namespace TOEIC.Entities;

/// <summary>
/// Thông tin import từ file DOCX. Chỉ ghi khi file đã được xác thực thành công.
/// </summary>
public class ToeicExamImport : Entity<long>
{
    public long ExamVersionId { get; set; }

    public string OriginalFileName { get; set; }

    /// <summary>SHA-256 của file, dạng hex 64 ký tự.</summary>
    public string FileHash { get; set; }

    public long ImportedByUserId { get; set; }

    public DateTime ImportedAt { get; set; }

    /// <summary>Phiên bản bộ phân tích (parser) đã dùng.</summary>
    public string ParserVersion { get; set; }

    public virtual ToeicExamVersion ExamVersion { get; set; }
    public virtual User ImportedByUser { get; set; }
}
