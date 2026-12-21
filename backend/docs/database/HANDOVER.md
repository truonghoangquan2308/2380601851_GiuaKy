# Bàn giao - Cơ sở dữ liệu TOEIC Reading

Tài liệu tổng hợp để bàn giao cho người tiếp nhận. Chi tiết xem các file trong `backend/docs/database/`.

## 1. Trạng thái

| Hạng mục | Trạng thái |
|---|---|
| Entity + EF Core configuration (14 bảng) | Xong |
| DbContext đã tích hợp (`TOEICDbContext`) | Xong |
| Migration `20261221064922_Added_Toeic_Reading_Database` | Xong, có trigger khóa bài làm đã nộp |
| Build solution `TOEIC.sln` | Đạt (0 error) |
| Model khớp migration | Đạt (`has-pending-model-changes`: không thay đổi) |
| Tạo DB local `TOEICDb` bằng TOEIC.Migrator | Đạt |
| Kiểm thử ràng buộc (`scripts/verify_schema.sql`) | 30/30 PASS, dữ liệu test rollback |
| Import DOCX (parser, validate, rollback ở tầng ứng dụng) | Chưa làm |
| Publish/grading/auto-submit ở tầng ứng dụng | Chưa làm |

## 2. File bàn giao

Entity: `backend/aspnet-core/src/TOEIC.Core/Entities/` (14 file + 3 enum: `ExamVersionStatus`, `ExamSessionStatus`, `AttemptStatus`).

Cấu hình EF: `backend/aspnet-core/src/TOEIC.EntityFrameworkCore/EntityFrameworkCore/Configurations/` (14 file `*Configuration.cs`).

DbContext: `backend/aspnet-core/src/TOEIC.EntityFrameworkCore/EntityFrameworkCore/TOEICDbContext.cs`.

Migration: `backend/aspnet-core/src/TOEIC.EntityFrameworkCore/Migrations/20261221064922_Added_Toeic_Reading_Database.cs` (+ `.Designer.cs`), snapshot `TOEICDbContextModelSnapshot.cs` đã cập nhật.

Tài liệu và script: `backend/docs/database/`
- `ERD.md` - sơ đồ Mermaid và bảng khóa kép.
- `DATABASE-DESIGN.md` - mô tả từng bảng, cột, ràng buộc.
- `DBML.dbml` - nguồn cho dbdiagram.io.
- `HANDOVER.md` - file này.
- `scripts/verify_schema.sql` - 30 kiểm thử ràng buộc, chạy trong transaction rollback.
- `scripts/TOEIC_FullSchema_Idempotent.sql` - script EF Core idempotent từ ABP 10.2 đến schema TOEIC.

## 3. Thiết kế chính

- Tái sử dụng ABP: `StudentProfiles.UserId` -> `AbpUsers`. Không tạo Users/Roles mới.
- Audit theo ABP: `CreationTime`/`CreatorUserId` thay cho `CreatedAt`/`CreatedByUserId` trong đề bài.
- Trạng thái lưu `nvarchar(20)` kèm `CHECK`.
- Toàn vẹn chéo bảng bằng FK kép, ví dụ:
  - Câu thuộc đúng phiên bản đề của nhóm bài đọc.
  - Đáp án đúng là lựa chọn của chính câu đó.
  - Bài làm dùng đúng phiên bản của ca thi.
  - Đáp án sinh viên chỉ chọn lựa chọn đã hiển thị trong lượt thi đó.
- Hoán vị: `ToeicAttemptQuestions` và `ToeicAttemptOptions` lưu thứ tự thực tế; nhận diện lựa chọn bằng `OptionId` gốc.
- Điểm: `TotalCorrect`, `TotalIncorrect`, `TotalUnanswered`, `RawScore = số câu đúng`. Không quy đổi TOEIC.
- Xóa: `RESTRICT` ở mọi FK nghiệp vụ; xóa mềm đề qua ABP `IsDeleted`.
- Trigger `TR_ToeicAttemptAnswers_LockSubmitted`: chặn INSERT/UPDATE/DELETE đáp án khi bài làm đã nộp.

## 4. Hướng dẫn tạo database

Yêu cầu: SQL Server (đã kiểm thử trên SQL Server 16, instance mặc định, Windows), .NET SDK 9 và runtime ASP.NET Core 9.

Chuỗi kết nối (không đưa mật khẩu vào source):
- Mặc định `TOEIC.Web.Host/appsettings.json` và `TOEIC.Migrator/appsettings.json`: `Server=localhost; Database=TOEICDb; Trusted_Connection=True; TrustServerCertificate=True;`
- SQL authentication: dùng biến môi trường `ConnectionStrings__Default` hoặc user-secrets, không ghi vào file đã commit.

Tạo/cập nhật database:

```powershell
cd D:\2380601851_GiuaKy\backend\aspnet-core
dotnet build TOEIC.sln
dotnet .\src\TOEIC.Migrator\bin\Debug\net9.0\TOEIC.Migrator.dll -q
```

Hoặc chạy script SQL thủ công:

```powershell
sqlcmd -S localhost -E -C -d TOEICDb -b -i .\docs\database\scripts\TOEIC_FullSchema_Idempotent.sql
```

Thêm migration mới (cần `dotnet-ef` 9.0.5 để khớp EF Core 9.0.5):

```powershell
dotnet ef migrations add <Ten> --project src\TOEIC.EntityFrameworkCore --startup-project src\TOEIC.Web.Host --context TOEICDbContext
```

Kiểm thử ràng buộc:

```powershell
sqlcmd -S localhost -E -C -d TOEICDb -b -i .\docs\database\scripts\verify_schema.sql
```

Lưu ý: script kiểm thử cần `QUOTED_IDENTIFIER ON` (đã có trong script) vì có filtered index.

## 5. Kết quả kiểm thử đã chạy

- Build `TOEIC.sln`: 0 error.
- `dotnet ef migrations has-pending-model-changes`: không có thay đổi.
- Migrator `-q` trên DB mới `TOEICDb`: thành công, lịch sử migration có `20261221064922_Added_Toeic_Reading_Database`.
- Có 14 bảng TOEIC, 24 FK nghiệp vụ, 29 CHECK, 1 trigger.
- `verify_schema.sql`: 30 test, 30 PASS, 0 FAIL. Gồm ràng buộc đơn bảng, khóa kép, trigger khóa bài làm, xóa đề có dữ liệu bị chặn, rollback test, và test import lỗi rollback toàn bộ.
- Sau test: DB không còn dữ liệu test (`ToeicExams = 0`, `ToeicExamAttempts = 0`).

Chưa chạy: `TOEIC.Web.Host` (chưa chạy API), chưa có test C#/xUnit.

## 6. Môi trường máy đã thay đổi

- Cài qua winget: `Microsoft.DotNet.AspNetCore.9` (runtime 9.0.23) và `Microsoft.DotNet.Runtime.9`. Cần để chạy Migrator và EF tools.
- `dotnet-ef` 9.0.5 cài vào thư mục scratchpad (`--tool-path`), không vào repo.

## 7. Vấn đề còn tồn tại

1. **Import DOCX chưa làm.** Đề thi giữa kỳ v4 yêu cầu Tags bắt đầu bằng mã sinh viên, ví dụ `[2386400700_ABC]`. Mã sinh viên thực tế là `2380601851`. Cú pháp Tags chưa được giảng viên xác nhận, nên chưa định nghĩa parser. Cần xác nhận bộ Tags trước khi làm.
2. **Chưa có dữ liệu đề mẫu.** Reading v05 (100 câu) chưa được nạp vào DB. Cần parser hoặc script seed.
3. **Ràng buộc nghiệp vụ ở tầng ứng dụng, chưa có trong DB:**
   - Mỗi câu phải đúng 4 lựa chọn trước khi xuất bản.
   - Phiên bản đã xuất bản và đã có bài làm không được sửa trực tiếp.
   - Chỉ tạo ca thi trên phiên bản `Published`.
   - Chỉ sinh viên thuộc ca `Active` mới được vào thi.
   - Tự nộp khi hết giờ; chấm điểm phía backend.
   - Import phải rollback toàn bộ khi file lỗi (DB đã có transaction test, nhưng pipeline import chưa có).
4. **Trigger khóa bài làm** chỉ chặn đáp án. Chưa có khóa tương tự cho `ToeicExamAttempts` (ví dụ đổi `Status` ngược lại).
5. **Ca thi không kiểm tra trạng thái đề** ở DB.
6. **Chưa có API/service** cho sinh viên; cần đảm bảo DTO không trả `ToeicQuestionAnswerKeys` khi đang thi.
7. **Chưa kiểm thử trên SQL Server khác** (Azure SQL, Docker, SQL Auth). Chỉ đã chạy trên instance local.
8. **Quyết định cần người phụ trách xác nhận:** đổi tên `CreatedAt`/`CreatedByUserId` thành `CreationTime`/`CreatorUserId` theo ABP; đặt docs tại `backend/docs/database/`.
