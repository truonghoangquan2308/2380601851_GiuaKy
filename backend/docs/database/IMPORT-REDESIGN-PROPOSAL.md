# Đề xuất điều chỉnh database cho import ngân hàng câu hỏi từ file Word

Trạng thái: **đề xuất, chờ xác nhận**. Phần kiến trúc dùng chung Website + Mobile, ERD v2, luồng làm bài và kịch bản nghiệm thu nằm ở `ARCHITECTURE-AND-ERD-V2.md`. Chưa tạo migration, chưa đổi entity, chưa đụng `TOEICDb`.
Ngày: 21/12/2026.

## 1. Những gì đã đọc

`HANDOVER.md`, `DATABASE-DESIGN.md`, `ERD.md`, `DBML.dbml`, `verify_schema.sql`, `TOEICDbContext.cs`, 14 entity, các configuration liên quan, và các tệp trong Downloads.

## 2. Điểm chưa được xác nhận: cú pháp Tags

Không có tài liệu nào trong tay mô tả "Bộ Tags 2380601851":

| Nguồn | Nội dung thực tế |
|---|---|
| Đề bài / HANDOVER / DB docs | Chỉ nhắc "import DOCX" và "Chưa làm" |
| Ảnh Figma | Chỉ có nhãn "Bộ Tags 2380601851", 4 nhóm ý (nội dung câu hỏi, lựa chọn và đáp án đúng, gợi ý, hoán vị) và dòng Tags hiển thị `2380601851 · Part 5 · Q001` |
| `Reading v05.pdf` (31 trang, ~10 MB) | **Đề thi gốc**, không phải quy cách Tags. Câu đánh số **101–200** (Part 5: 101–130, Part 6: 131–146, Part 7: 147–200), có hình/biểu mẫu |
| `2380601851_Trương Hoàng Quân.docx` | Báo cáo bài tập Flutter, không liên quan |
| `TOEIC.zip` | Source backend |

**Hệ quả:** parser tôi viết ở lượt trước dùng cú pháp `[2380601851|P5|Q001|CONTENT]` do tôi tự đặt. Đó là suy đoán, vi phạm nguyên tắc "không tự suy đoán". Hai tệp mẫu `toeic_reading_de_07*.docx` cũng do tôi tự sinh, không phải tệp của giảng viên. Cần thay bằng quy cách chính thức trước khi dùng thật.

Cần giảng viên (hoặc bạn) xác nhận:

1. Cú pháp từng tag: mở/đóng, dạng text hay form, có phân biệt hoa thường không.
2. Tag cho: nội dung câu, bốn đáp án A–D, đáp án đúng, gợi ý, hoán vị, đoạn văn Part 6, tài liệu Part 7 (Email, Notice, Article, Form, Chat), ảnh.
3. Cách đánh dấu chỗ trống Part 6 và liên kết với câu (`131`…`134`); câu chèn câu Part 7 (vị trí [1]–[4]).
4. Đánh số câu: dùng 101–200 như `Reading v05.pdf`, hay 1–100 như Figma (`Q001`)? Hiện parser ép 1–100.
5. Một file = một đề? Mã đề và tên đề lấy từ đâu (tag hay tên file)?
6. Hình/biểu mẫu trong Part 7 có nằm trong DOCX không, đặt ở đâu?
7. Hoán vị câu/đáp án khai báo trong file hay chỉ chọn trên giao diện?
8. Chính sách trùng: cùng file hash thì chặn hẳn hay cho import lại thành phiên bản mới?

## 3. Đánh giá thiết kế hiện tại

Giữ nguyên, đủ dùng: `ToeicExams`, `ToeicExamVersions`, `ToeicPassageGroups`, `ToeicPassageDocuments`, `ToeicQuestions`, `ToeicQuestionOptions`, `ToeicQuestionAnswerKeys`, `ToeicExamSessions`, `ToeicExamAttempts`, `ToeicAttemptQuestions`, `ToeicAttemptOptions`, `ToeicAttemptAnswers`, `StudentProfiles`.

| Yêu cầu | Hiện trạng | Kết luận |
|---|---|---|
| Part 5 độc lập, 4 đáp án, 1 đúng | Question + 4 Option (CHECK A–D, unique theo mã) + AnswerKey | Đủ |
| Part 6 nhóm đoạn văn, chỗ trống | PassageGroup + `PlaceholderKey` (CHECK bắt buộc với Part 6) | Đủ. Chưa ràng buộc `PlaceholderKey` duy nhất trong nhóm: nên thêm index unique lọc |
| Part 7 nhiều tài liệu, nhiều câu chung nhóm | PassageGroup → nhiều `PassageDocument` (`DocumentType` tự do, có `ImagePath`) | Đủ, không sao chép đoạn văn |
| Số câu | `QuestionNumber > 0`, unique theo phiên bản | Đủ cho cả 1–100 và 101–200 |
| Ca thi/bài làm gắn phiên bản | `ExamVersionId` có FK kép | Đủ |
| Bài làm giữ thứ tự đã phát | `AttemptQuestions`, `AttemptOptions` | Đủ, nhưng **nội dung câu vẫn có thể bị sửa** (xem dưới) |
| Metadata nguồn | `ToeicExamImports` | **Thiếu nhiều** |

### Khoảng trống cần sửa

1. **`ToeicExamImports` chỉ ghi được import thành công.** `ExamVersionId` bắt buộc nên không lưu được lần thất bại, không có trạng thái, không có đường dẫn file gốc, không có lỗi. Unique `(ExamVersionId, FileHash)` không chặn cùng file import thành hai đề khác nhau.
2. **Chưa có bảng lỗi import.**
3. **Luồng hiện tại của app không an toàn theo yêu cầu**: import xong là lưu luôn (không bước giảng viên xác nhận), không lưu file gốc, không ghi lịch sử thất bại. Phải làm lại theo luồng mới.
4. **Phiên bản đã có bài làm vẫn sửa được** ở tầng DB: trigger hiện chỉ khóa `ToeicAttemptAnswers`. Câu, đáp án, đáp án đúng, nhóm đoạn văn của phiên bản đã dùng chưa được khóa.
5. **"Đủ 4 đáp án trước khi xuất bản" chưa được DB ép**: ràng buộc hiện chỉ chặn trùng mã và sai mã, không đếm đủ 4, và `AnswerKey` là tùy chọn.
6. **Chưa có cách tạo phiên bản mới từ đề đã xuất bản** (nhân bản). Hiện app chỉ cho sửa bản nháp.

## 4. Đề xuất thay đổi (migration bổ sung, không sửa migration cũ)

### 4.1 Sửa `ToeicExamImports`

Thêm cột:

| Cột | Kiểu | Ghi chú |
|---|---|---|
| Status | nvarchar(20), CHECK | `Uploaded`, `Validating`, `Failed`, `ReadyForReview`, `Imported`, `Cancelled` |
| StoragePath | nvarchar(500) | Đường dẫn tương đối của file gốc (không phải nội dung) |
| FileSizeBytes | bigint | |
| ValidatedAt | datetime2 NULL | Lúc parse/validate xong |
| ImportedConfirmedAt | datetime2 NULL | Lúc giảng viên xác nhận và commit thành công |
| ConfirmedByUserId | bigint NULL | FK `AbpUsers` |
| TotalQuestions, Part5Count, Part6Count, Part7Count, ErrorCount | int | Số liệu để hiển thị xem trước |

Đổi:
- `ExamVersionId` thành **NULL** (chỉ có giá trị khi `Imported`). CHECK: `Status='Imported'` ⇔ `ExamVersionId IS NOT NULL`.
- Bỏ unique `(ExamVersionId, FileHash)`; thay bằng **unique lọc `FileHash` WHERE `Status='Imported'`** để chặn import trùng, vẫn giữ được các lần thất bại cùng hash.
- Index `(Status, ImportedAt)`.

`ImportedAt` hiểu là "thời điểm tải lên" (giữ nguyên tên để không phá dữ liệu cũ).

### 4.2 Bảng mới `ToeicImportErrors`

`Id`, `ImportId` (FK RESTRICT), `ErrorCode` nvarchar(50), `Severity` (`Error`/`Warning`, CHECK), `QuestionNumber` int NULL, `PartNumber` int NULL, `TagName` nvarchar(100) NULL, `SourceLocation` nvarchar(200) NULL (đoạn/dòng trong DOCX), `ErrorMessage` nvarchar(1000), `CreationTime`. Index `(ImportId)`, `(ImportId, QuestionNumber)`.

Bộ `ErrorCode` bao phủ: câu hỏi thiếu/trùng, đáp án thiếu, đáp án đúng thiếu/sai, tag sai/thiếu, số thứ tự, nhóm đoạn văn, vị trí chỗ trống, nội dung tài liệu.

### 4.3 Lưu file gốc

Ngoài DB: thư mục `App_Data/imports/{yyyy}/{guid}.docx` trong content root của backend (không nằm trong `wwwroot`, không public). DB chỉ giữ `StoragePath`, `FileHash`, kích thước. Nội dung DOCX **không** được chép vào bảng câu hỏi.

### 4.4 Luồng import

```
Upload (lưu file, Status=Uploaded, ghi hash, kiểm tra trùng Imported)
 → Validating (parse + validate, KHÔNG ghi bảng câu hỏi)
 → Failed (ghi ToeicImportErrors; giữ file + lịch sử)  |  ReadyForReview
 → Giảng viên xem trước và xác nhận
 → 1 transaction: parse lại từ file gốc (kiểm hash khớp) → tạo Exam/Version/Group/Document/Question/Option/AnswerKey/…
      → Import.Status=Imported, ExamVersionId gán
 → lỗi bất kỳ: rollback toàn bộ, Import.Status=Failed + lỗi
```

Chọn **parse lại từ file gốc khi xác nhận** thay vì lưu JSON trung gian: không có bản sao nội dung thứ hai, kết quả xác nhận luôn khớp file có hash đã lưu. Đổi lại parser phải xác định (deterministic).

### 4.5 Ràng buộc và trigger bổ sung

- `TR_ToeicExamVersions_PublishGuard`: chặn chuyển `Published` nếu còn câu nào không đủ 4 đáp án A–D hoặc thiếu `AnswerKey`, hoặc `TotalQuestions` không khớp số câu thực.
- `TR_Toeic*_LockUsedVersion` (Question, Option, AnswerKey, PassageGroup, PassageDocument): chặn INSERT/UPDATE/DELETE khi phiên bản đã có `ToeicExamAttempts`. Cân nhắc khóa luôn mọi phiên bản `Published`; khi cần sửa thì nhân bản thành `VersionNumber` mới.
- Unique lọc `PlaceholderKey` theo `(PassageGroupId, PlaceholderKey)` cho Part 6.
- Giữ `RESTRICT` mọi FK; lịch sử lượt thi không bị xóa khi cập nhật đề.

### 4.6 Việc ngoài DB (sau khi thống nhất)

Cập nhật entity/configuration/DbContext, thêm enum `ImportStatus`, viết lại `ExamAppService.Import` thành 3 bước (upload, validate, confirm), thêm chức năng nhân bản phiên bản, sửa giao diện Import theo luồng mới (Figma đang có bước 2 "Kiểm tra và Import" và bước 3 "Xem trước đề thi"; cần thêm nút xác nhận mà Figma chưa có).

## 5. Kế hoạch triển khai sau khi được duyệt

1. `BACKUP DATABASE TOEICDb` ra tệp `.bak` (chưa làm).
2. Tạo `TOEICDb_v2` bằng `TOEIC.Migrator` (đặt `ConnectionStrings__Default`), kiểm thử migration mới và trigger ở đó, giữ nguyên `TOEICDb`.
3. Mở rộng `verify_schema.sql` (import, lỗi, khóa phiên bản, publish guard) và thêm test cho transaction import (rollback khi lỗi giữa chừng).
4. Khi xác minh xong, mới áp migration lên `TOEICDb`. Dữ liệu thử TR-002 và ca thi thử chỉ xóa sau khi bạn xác nhận.
5. Cập nhật `HANDOVER.md`, `ERD.md`, `DATABASE-DESIGN.md`, `DBML.dbml`.

## 6. Việc cần bạn quyết định

- Cung cấp quy cách Tags chính thức (mục 2) và, nếu có, một tệp DOCX mẫu của giảng viên.
- Đồng ý hướng ở mục 4 (đặc biệt: parse lại khi xác nhận; khóa mọi phiên bản đã xuất bản).
