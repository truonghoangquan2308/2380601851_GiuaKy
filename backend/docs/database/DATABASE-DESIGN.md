# Thiết kế cơ sở dữ liệu TOEIC Reading

Tài liệu mô tả từng bảng, cột, kiểu dữ liệu và ràng buộc. Sơ đồ quan hệ xem [ERD.md](ERD.md). Nguồn sự thật: entity trong `TOEIC.Core/Entities` và cấu hình trong `TOEIC.EntityFrameworkCore/EntityFrameworkCore/Configurations`.

Quy ước chung:
- Khóa chính `Id` kiểu `bigint` IDENTITY (ABP `Entity<long>`).
- Chuỗi tiếng Việt dùng `nvarchar`; nội dung bài đọc dài dùng `nvarchar(max)`; thời gian dùng `datetime2` (UTC); điểm dùng `decimal(6,2)`.
- Trạng thái lưu dạng chuỗi (`nvarchar(20)`) kèm `CHECK`, dễ đọc khi truy vấn trực tiếp.
- Mọi FK nghiệp vụ dùng `ON DELETE RESTRICT`, trừ các bảng con thuộc sở hữu trực tiếp của bản nháp (tài liệu bài đọc, lựa chọn). Bài làm không bao giờ bị xóa theo dây chuyền.

---

## Nhóm A - Người dùng

### StudentProfiles
Hồ sơ mở rộng của sinh viên. Tài khoản đăng nhập nằm ở `AbpUsers`.

| Cột | Kiểu | NULL | Ghi chú |
|---|---|---|---|
| Id | bigint | Không | PK, IDENTITY |
| UserId | bigint | Không | FK -> `AbpUsers.Id` (RESTRICT), UNIQUE (1 user = 1 hồ sơ) |
| StudentCode | nvarchar(20) | Không | UNIQUE, ví dụ `2380601851` |
| ClassName | nvarchar(50) | Có | Ví dụ `DHTI15A5HN` |
| CreationTime | datetime2 | Không | ABP `ICreationAudited` |
| CreatorUserId | bigint | Có | ABP `ICreationAudited` |

---

## Nhóm B - Đề thi

### ToeicExams
Đề thi mức khái niệm. Có xóa mềm (ABP `IFullAudited`).

| Cột | Kiểu | NULL | Ghi chú |
|---|---|---|---|
| Id | bigint | Không | PK |
| ExamCode | nvarchar(50) | Không | Ví dụ `READING_V05`. UNIQUE với bản ghi `IsDeleted = 0` (filtered unique index) |
| Title | nvarchar(500) | Không | |
| Description | nvarchar(2000) | Có | |
| CreationTime, CreatorUserId | datetime2, bigint | Không, Có | Audit ABP |
| LastModificationTime, LastModifierUserId | datetime2, bigint | Có | Audit ABP |
| IsDeleted, DeletionTime, DeleterUserId | bit, datetime2, bigint | Không, Có, Có | Xóa mềm ABP |

Index: `UX_ToeicExams_ExamCode_Active` (unique filtered), `IX_ToeicExams_IsDeleted`.

### ToeicExamVersions
Phiên bản đề. Ca thi tham chiếu đúng một phiên bản.

| Cột | Kiểu | NULL | Ghi chú |
|---|---|---|---|
| Id | bigint | Không | PK |
| ExamId | bigint | Không | FK -> `ToeicExams.Id` (RESTRICT) |
| VersionNumber | int | Không | `CHECK > 0`; UNIQUE (ExamId, VersionNumber) |
| Status | nvarchar(20) | Không | Mặc định `Draft`; `CHECK IN ('Draft','Published','Archived')` |
| DurationMinutes | int | Không | Mặc định 75; `CHECK > 0` |
| TotalQuestions | int | Không | Mặc định 100; `CHECK > 0` |
| ShuffleQuestions | bit | Không | Mặc định 0 |
| ShuffleAnswers | bit | Không | Mặc định 0 |
| PublishedAt | datetime2 | Có | `CHECK`: Draft thì NULL; Published/Archived thì bắt buộc |
| CreationTime, CreatorUserId | datetime2, bigint | Không, Có | Audit ABP |

Khóa thay thế: `AK_ToeicExamVersions_Id_Exam (Id, ExamVersionId)` không dùng; xem bảng ràng buộc khóa kép trong ERD.

Index: `UX_ToeicExamVersions_Exam_Version`, `IX_ToeicExamVersions_Exam_Status`.

---

## Nhóm C - Bài đọc và câu hỏi

### ToeicPassageGroups
Nhóm bài đọc dùng chung cho nhiều câu (Part 6 và Part 7).

| Cột | Kiểu | NULL | Ghi chú |
|---|---|---|---|
| Id | bigint | Không | PK |
| ExamVersionId | bigint | Không | FK -> `ToeicExamVersions.Id` (RESTRICT) |
| PartNumber | int | Không | `CHECK IN (5,6,7)` |
| GroupNumber | int | Không | `CHECK > 0`; UNIQUE (ExamVersionId, PartNumber, GroupNumber) |
| Title | nvarchar(500) | Có | |
| Instructions | nvarchar(2000) | Có | |
| DisplayOrder | int | Không | |

Alternate key `(Id, ExamVersionId)` phục vụ FK kép từ `ToeicQuestions`.

### ToeicPassageDocuments
Tài liệu trong nhóm bài đọc. Một nhóm Part 7 có thể gồm nhiều tài liệu (email, thông báo, tờ rơi, biểu mẫu).

| Cột | Kiểu | NULL | Ghi chú |
|---|---|---|---|
| Id | bigint | Không | PK |
| PassageGroupId | bigint | Không | FK -> `ToeicPassageGroups.Id` (**CASCADE**) |
| DocumentType | nvarchar(50) | Có | Email, Notice, Article, Advertisement, Form, Web page... |
| Title | nvarchar(500) | Có | |
| Content | nvarchar(max) | Có | Văn bản; NULL nếu chỉ là ảnh |
| ImagePath | nvarchar(500) | Có | Đường dẫn tài nguyên ảnh (không lưu binary) |
| DisplayOrder | int | Không | UNIQUE (PassageGroupId, DisplayOrder) |

`CHECK`: `Content IS NOT NULL OR ImagePath IS NOT NULL`.

### ToeicQuestions
Câu hỏi. Nội dung bài đọc không sao chép vào câu hỏi; câu chỉ trỏ tới `PassageGroupId`.

| Cột | Kiểu | NULL | Ghi chú |
|---|---|---|---|
| Id | bigint | Không | PK |
| ExamVersionId | bigint | Không | FK -> `ToeicExamVersions.Id` (RESTRICT) |
| PassageGroupId | bigint | Có | FK kép `(PassageGroupId, ExamVersionId)` -> `ToeicPassageGroups (Id, ExamVersionId)` |
| PartNumber | int | Không | `CHECK IN (5,6,7)` |
| QuestionNumber | int | Không | `CHECK > 0`; UNIQUE (ExamVersionId, QuestionNumber) |
| QuestionText | nvarchar(2000) | Có | Part 5: câu có chỗ trống; Part 7: câu hỏi; Part 6: NULL |
| HintText | nvarchar(2000) | Có | Gợi ý trả lời, lưu riêng |
| PlaceholderKey | nvarchar(20) | Có | Part 6 bắt buộc (ví dụ `131`) |
| DisplayOrder | int | Không | |

`CHECK`:
- Part 5 không bắt buộc `PassageGroupId`; Part 6/7 bắt buộc (`PartNumber = 5 OR PassageGroupId IS NOT NULL`).
- Part 6 không cần `QuestionText` (`PartNumber = 6 OR QuestionText IS NOT NULL`).
- Part 6 bắt buộc `PlaceholderKey`.

### ToeicQuestionOptions
Lựa chọn của câu. Mỗi câu tối đa 4 lựa chọn A-D (đúng 4 được kiểm tra khi xuất bản, xem DATABASE-DECISIONS).

| Cột | Kiểu | NULL | Ghi chú |
|---|---|---|---|
| Id | bigint | Không | PK, ID gốc ổn định |
| QuestionId | bigint | Không | FK -> `ToeicQuestions.Id` (**CASCADE**) |
| OptionCode | nchar(1) | Không | `CHECK IN ('A','B','C','D')`; UNIQUE (QuestionId, OptionCode) |
| Content | nvarchar(1000) | Có | |
| ImagePath | nvarchar(500) | Có | |
| DisplayOrder | int | Không | `CHECK BETWEEN 1 AND 4`; UNIQUE (QuestionId, DisplayOrder) |

`CHECK`: `Content IS NOT NULL OR ImagePath IS NOT NULL`. Alternate key `(Id, QuestionId)`.

### ToeicQuestionAnswerKeys
Đáp án đúng, quan hệ 1-1 với câu hỏi. **Không được trả về cho API sinh viên khi đang thi.**

| Cột | Kiểu | NULL | Ghi chú |
|---|---|---|---|
| Id | bigint | Không | PK |
| QuestionId | bigint | Không | FK -> `ToeicQuestions.Id` (RESTRICT), UNIQUE |
| CorrectOptionId | bigint | Không | FK kép `(CorrectOptionId, QuestionId)` -> `ToeicQuestionOptions (Id, QuestionId)` |

---

## Nhóm E - Import Word

### ToeicExamImports
Chỉ ghi khi file DOCX đã xác thực thành công. Dữ liệu câu hỏi chỉ được ghi trong cùng một transaction.

| Cột | Kiểu | NULL | Ghi chú |
|---|---|---|---|
| Id | bigint | Không | PK |
| ExamVersionId | bigint | Không | FK -> `ToeicExamVersions.Id` (RESTRICT) |
| OriginalFileName | nvarchar(260) | Không | |
| FileHash | nchar(64) | Không | SHA-256 hex; `LEN = 64`; UNIQUE (ExamVersionId, FileHash) |
| ImportedByUserId | bigint | Không | FK -> `AbpUsers.Id` (RESTRICT) |
| ImportedAt | datetime2 | Không | |
| ParserVersion | nvarchar(20) | Không | Phiên bản bộ phân tích DOCX |

---

## Nhóm F - Ca thi

### ToeicExamSessions

| Cột | Kiểu | NULL | Ghi chú |
|---|---|---|---|
| Id | bigint | Không | PK |
| ExamVersionId | bigint | Không | FK -> `ToeicExamVersions.Id` (RESTRICT); alternate key `(Id, ExamVersionId)` |
| SessionName | nvarchar(200) | Không | |
| StartAt, EndAt | datetime2 | Không | `CHECK EndAt > StartAt` |
| DurationMinutes | int | Không | `CHECK > 0` |
| Status | nvarchar(20) | Không | Mặc định `Draft`; `CHECK IN ('Draft','Scheduled','Active','Closed')` |
| CreationTime, CreatorUserId | datetime2, bigint | Không, Có | Audit ABP |

Index: `IX_ToeicExamSessions_Status_Time (Status, StartAt, EndAt)` cho danh sách ca đang hoạt động; `IX_ToeicExamSessions_ExamVersion`.

---

## Nhóm G - Bài làm

### ToeicExamAttempts

| Cột | Kiểu | NULL | Ghi chú |
|---|---|---|---|
| Id | bigint | Không | PK |
| SessionId | bigint | Không | FK kép `(SessionId, ExamVersionId)` -> `ToeicExamSessions (Id, ExamVersionId)` |
| ExamVersionId | bigint | Không | Sao chép từ ca thi; FK -> `ToeicExamVersions.Id` |
| StudentUserId | bigint | Không | FK -> `AbpUsers.Id` (RESTRICT) |
| AttemptNumber | int | Không | `CHECK > 0`; UNIQUE (SessionId, StudentUserId, AttemptNumber) |
| StartedAt | datetime2 | Không | |
| DeadlineAt | datetime2 | Không | `CHECK DeadlineAt > StartedAt` |
| SubmittedAt | datetime2 | Có | `CHECK`: InProgress thì NULL; đã nộp thì bắt buộc |
| Status | nvarchar(20) | Không | Mặc định `InProgress`; `CHECK IN ('InProgress','Submitted','AutoSubmitted')` |
| TotalCorrect | int | Không | Mặc định 0; `>= 0` |
| TotalIncorrect | int | Không | Mặc định 0; `>= 0` |
| TotalUnanswered | int | Không | Mặc định 0; `>= 0` |
| RawScore | decimal(6,2) | Không | Mặc định 0; `>= 0`. Điểm thô = số câu đúng |

Index: `UX_ToeicExamAttempts_Session_Student_No`, `IX_ToeicExamAttempts_Student_Session` (bài thi theo sinh viên), `IX_ToeicExamAttempts_Session_Status` (kết quả theo ca).

### ToeicAttemptAnswers
Đáp án sinh viên. Mỗi cặp (bài làm, câu) có đúng một dòng, cho phép đổi đáp án trước khi nộp.

| Cột | Kiểu | NULL | Ghi chú |
|---|---|---|---|
| Id | bigint | Không | PK |
| AttemptId | bigint | Không | FK -> `ToeicExamAttempts.Id` (RESTRICT) |
| QuestionId | bigint | Không | FK -> `ToeicQuestions.Id` (RESTRICT); FK kép `(AttemptId, QuestionId)` -> `ToeicAttemptQuestions` |
| SelectedOptionId | bigint | Có | NULL = chưa trả lời; FK kép `(AttemptId, QuestionId, SelectedOptionId)` -> `ToeicAttemptOptions` |
| AnsweredAt | datetime2 | Có | |
| IsCorrect | bit | Có | NULL trước khi chấm |

Index: `UX_ToeicAttemptAnswers_Attempt_Question` (unique), `IX_ToeicAttemptAnswers_Question_IsCorrect (QuestionId, IsCorrect)` cho thống kê câu sai.

Trigger `TR_ToeicAttemptAnswers_LockSubmitted` (AFTER INSERT/UPDATE/DELETE): nếu bài làm có `Status <> 'InProgress'` thì `THROW 50001`, không cho sửa đáp án đã nộp.

---

## Nhóm H - Hoán vị

### ToeicAttemptQuestions
Thứ tự câu hỏi thực tế của một lượt thi.

| Cột | Kiểu | NULL | Ghi chú |
|---|---|---|---|
| Id | bigint | Không | PK |
| AttemptId | bigint | Không | FK kép `(AttemptId, ExamVersionId)` -> `ToeicExamAttempts (Id, ExamVersionId)` |
| ExamVersionId | bigint | Không | Sao chép từ bài làm |
| QuestionId | bigint | Không | FK kép `(QuestionId, ExamVersionId)` -> `ToeicQuestions (Id, ExamVersionId)` |
| DisplayOrder | int | Không | `CHECK > 0`; UNIQUE (AttemptId, DisplayOrder) |

UNIQUE (AttemptId, QuestionId) là alternate key `AK_ToeicAttemptQuestions_Attempt_Question`.

### ToeicAttemptOptions
Thứ tự và nhãn hiển thị của lựa chọn trong một lượt thi. Nhận diện bằng `OptionId` gốc, không phụ thuộc nhãn A-D sau hoán vị.

| Cột | Kiểu | NULL | Ghi chú |
|---|---|---|---|
| Id | bigint | Không | PK |
| AttemptId | bigint | Không | FK -> `ToeicExamAttempts.Id` (RESTRICT) |
| QuestionId | bigint | Không | FK kép `(AttemptId, QuestionId)` -> `ToeicAttemptQuestions` |
| OptionId | bigint | Không | FK kép `(OptionId, QuestionId)` -> `ToeicQuestionOptions (Id, QuestionId)` |
| DisplayOrder | int | Không | `CHECK BETWEEN 1 AND 4`; UNIQUE (AttemptId, QuestionId, DisplayOrder) |
| DisplayLabel | nchar(1) | Không | `CHECK IN ('A','B','C','D')`; UNIQUE (AttemptId, QuestionId, DisplayLabel) |

Alternate key `(AttemptId, QuestionId, OptionId)` phục vụ FK từ `ToeicAttemptAnswers`.

---

## Tham chiếu ABP

| Bảng ABP | Dùng cho |
|---|---|
| `AbpUsers` | Tài khoản giảng viên và sinh viên (FK từ StudentProfiles, ToeicExamImports, ToeicExamAttempts) |
| `AbpRoles`, `AbpUserRoles`, `AbpPermissions`... | Phân quyền vai trò, không tạo bảng mới |
| `AbpAuditLogs`, `AbpEntityChanges`... | Audit ABP, bật sẵn |
