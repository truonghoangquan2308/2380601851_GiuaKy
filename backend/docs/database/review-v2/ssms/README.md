# Sơ đồ SSMS của database hiện tại `TOEICDb`

Chụp ngày 21/12/2026 từ SQL Server Management Studio 22, kết nối `localhost`, database `TOEICDb`.
**Đây là sơ đồ của database ĐANG CHẠY, không phải ERD V2.** Các thay đổi V2 (`ToeicImportErrors`, `ToeicSessionParticipants`, trạng thái `Stopped`, cột/trigger mới) chưa được triển khai nên không có trong ảnh.

## Việc đã làm trong TOEICDb (có chủ dự án đồng ý)

Trước đó `dbo.sysdiagrams` chưa tồn tại. Chủ dự án chọn phương án A (cài ngay trong `TOEICDb`). SSMS đã tạo support objects (`dbo.sysdiagrams` và các thủ tục đi kèm) và lưu một diagram tên `TOEICDb_Current_Schema` (1 dòng trong `sysdiagrams`). Không tạo/sửa bảng nghiệp vụ, không thêm/sửa FK, không chạy migration, không tạo `TOEICDb_v2`.

## Tệp

| Tệp | Nội dung |
|---|---|
| `TOEICDb-current-schema-diagram.jpg` | Sơ đồ chính: 14 bảng TOEIC + `AbpUsers`, hiển thị tên bảng và 24 đường FK |
| `TOEICDb-current-schema-diagram-ssms-window.jpg` | Toàn cửa sổ SSMS, cùng sơ đồ |
| `TOEICDb-current-schema-diagram-keys-view.jpg` | Chế độ "Keys" (cột khóa); một số bảng bị cuộn nên không thấy hết cột |
| `TOEICDb-tables.txt`, `TOEICDb-foreign-keys.txt` | Truy vấn `sys.tables`, `sys.foreign_keys` (14 bảng, 24 FK) |

## Đối chiếu với `ERD.md` (hiện trạng)

- Bảng: 14 bảng TOEIC (13 bảng `Toeic*` + `StudentProfiles`) trong DB khớp với 14 entity trong `ERD.md`.
- Quan hệ: `ERD.md` vẽ 22 đường (1 đường `AbpUsers -> ToeicExamSessions` là `CreatorUserId`, không có FK, đã ghi chú). DB có 24 FK vì có thêm các FK khóa kép mà Mermaid không vẽ: `ToeicExamAttempts -> ToeicExamVersions`, `ToeicAttemptOptions -> ToeicExamAttempts`, `ToeicAttemptAnswers -> ToeicAttemptQuestions`. `ERD.md` đã ghi các khóa kép trong mục "Ràng buộc khóa kép".
- `AbpUsers` có thêm các FK tự tham chiếu của ABP (`CreatorUserId`, `DeleterUserId`, `LastModifierUserId`), thấy trong sơ đồ nhưng không thuộc 24 FK của bảng TOEIC.

## Phần nào đã triển khai, phần nào mới là đề xuất

| Hạng mục | Trạng thái |
|---|---|
| 14 bảng, 24 FK, trigger khóa đáp án sau nộp | **Đã triển khai** (thấy trong ảnh và truy vấn) |
| `ToeicExamImports` mở rộng, `ToeicImportErrors`, `ToeicSessionParticipants` | **Đề xuất V2**, chưa có |
| `Stopped`, `AccessMode`, `ScaledScore`, `GradedAt`, các trigger mới | **Đề xuất V2**, chưa có |
