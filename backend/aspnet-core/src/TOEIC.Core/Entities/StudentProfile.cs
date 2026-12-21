using Abp.Domain.Entities;
using Abp.Domain.Entities.Auditing;
using System;
using TOEIC.Authorization.Users;

namespace TOEIC.Entities;

/// <summary>
/// Thông tin mở rộng của sinh viên. Tài khoản đăng nhập dùng AbpUsers (ABP Identity).
/// </summary>
public class StudentProfile : Entity<long>, ICreationAudited
{
    public long UserId { get; set; }

    /// <summary>Mã sinh viên, ví dụ 2380601851.</summary>
    public string StudentCode { get; set; }

    /// <summary>Lớp học, ví dụ DHTI15A5HN.</summary>
    public string ClassName { get; set; }

    public DateTime CreationTime { get; set; }
    public long? CreatorUserId { get; set; }

    public virtual User User { get; set; }
}
