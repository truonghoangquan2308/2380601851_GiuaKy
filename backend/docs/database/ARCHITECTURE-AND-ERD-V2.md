# Thiết kế v2: kiến trúc dùng chung Website + Mobile, ERD và luồng nghiệp vụ

Trạng thái: **đề xuất, chờ duyệt**. Chưa tạo migration, chưa sửa entity, chưa đổi database. Các tài liệu hiện có (`ERD.md`, `DATABASE-DESIGN.md`, `DBML.dbml`) vẫn mô tả đúng DB đang chạy; bản đề xuất nằm ở file này, `DBML-v2-PROPOSED.dbml` và `IMPORT-REDESIGN-PROPOSAL.md` (chi tiết import).

Quy ước: **[có]** = đã có trong DB hiện tại; **[mới]** = đề xuất thêm; **[sửa]** = đề xuất sửa bảng hiện có.

## 1. Kiến trúc hai nền tảng dùng chung Backend

```mermaid
flowchart LR
  subgraph Clients
    W["Website giảng viên<br/>TOEIC.Web.Mvc (Razor)"]
    M["Mobile sinh viên<br/>Flutter / Dart"]
  end
  subgraph Backend["Backend ABP 10.2 / .NET 9"]
    H["TOEIC.Web.Host<br/>REST API + JWT (TokenAuth)"]
    A["TOEIC.Application<br/>Application Services (nghiệp vụ duy nhất)"]
    C["TOEIC.Core<br/>Entity + Domain Managers<br/>(ImportManager, AttemptManager, GradingManager)"]
    F[("App_Data/imports<br/>file DOCX gốc")]
  end
  DB[("SQL Server<br/>MỘT database")]
  W -- "gọi trực tiếp (DI)" --> A
  M -- "HTTPS + Bearer token" --> H
  H --> A
  A --> C
  C --> DB
  A --> F
```

Nguyên tắc:
- Website và Host cùng tham chiếu `TOEIC.Application`; Mobile chỉ đi qua Host. Không ai nối thẳng SQL Server ngoài Backend.
- Logic chấm điểm, kiểm tra thời gian, tạo lượt thi nằm trong **Domain Manager ở `TOEIC.Core`** để cả hai nền tảng dùng chung; app service chỉ ghép quyền và DTO.
- Một cấu hình chuỗi kết nối: `TOEIC.Web.Mvc/appsettings.json`, `TOEIC.Web.Host/appsettings.json` và `TOEIC.Migrator/appsettings.json` phải trỏ cùng một database. Giai đoạn thử: cả ba cùng trỏ `TOEICDb_v2`; sau nghiệm thu: cả ba cùng trỏ DB chính thức. Không để Website dùng `TOEICDb` trong khi Mobile dùng `TOEICDb_v2`.
- Đăng nhập: duy nhất `AbpUsers` + `api/TokenAuth/Authenticate` (Host) cho Mobile, cookie ABP cho Website. Vai trò ABP: `Lecturer`, `Student` (không tạo bảng mới).

## 2. ERD (đề xuất v2)

```mermaid
erDiagram
  AbpUsers ||--o| StudentProfiles : "hồ sơ"
  ToeicExams ||--|{ ToeicExamVersions : "phiên bản"
  ToeicExamVersions ||--o{ ToeicPassageGroups : "nhóm bài đọc"
  ToeicPassageGroups ||--|{ ToeicPassageDocuments : "tài liệu"
  ToeicExamVersions ||--|{ ToeicQuestions : "câu hỏi"
  ToeicPassageGroups |o--o{ ToeicQuestions : "dùng chung đoạn văn"
  ToeicQuestions ||--|{ ToeicQuestionOptions : "4 đáp án"
  ToeicQuestions ||--|| ToeicQuestionAnswerKeys : "đáp án đúng"
  ToeicQuestionOptions ||--o| ToeicQuestionAnswerKeys : "là đáp án đúng"
  ToeicExamImports |o--o| ToeicExamVersions : "tạo ra (khi Imported)"
  ToeicExamImports ||--o{ ToeicImportErrors : "lỗi [mới]"
  AbpUsers ||--o{ ToeicExamImports : "upload / xác nhận"
  ToeicExamVersions ||--o{ ToeicExamSessions : "ca thi"
  ToeicExamSessions ||--o{ ToeicSessionParticipants : "danh sách được thi [mới]"
  AbpUsers ||--o{ ToeicSessionParticipants : ""
  ToeicExamSessions ||--o{ ToeicExamAttempts : "lượt thi"
  AbpUsers ||--o{ ToeicExamAttempts : "sinh viên"
  ToeicExamAttempts ||--|{ ToeicAttemptQuestions : "thứ tự câu đã phát"
  ToeicAttemptQuestions ||--|{ ToeicAttemptOptions : "thứ tự đáp án đã phát"
  ToeicAttemptQuestions ||--o| ToeicAttemptAnswers : "câu trả lời"
  ToeicAttemptOptions ||--o{ ToeicAttemptAnswers : "đáp án đã chọn"
```

Bảng khóa kép giữ nguyên như `ERD.md` hiện tại (câu thuộc đúng phiên bản của nhóm; đáp án đúng thuộc chính câu đó; bài làm đúng phiên bản của ca; đáp án chọn chỉ nằm trong các lựa chọn đã phát). Mọi liên kết dùng `Id` bigint ổn định; không dùng tên đề, mã đề hay số thứ tự câu làm khóa liên kết giữa các nền tảng.

### Thay đổi so với DB hiện tại

| Bảng | Loại | Nội dung |
|---|---|---|
| `ToeicExamImports` | [sửa] | Thêm `Status`, `StoragePath`, `FileSizeBytes`, `ValidatedAt`, `ConfirmedAt`, `ConfirmedByUserId`, các cột đếm; `ExamVersionId` thành NULL; unique lọc `FileHash` khi `Imported` (chi tiết ở `IMPORT-REDESIGN-PROPOSAL.md`) |
| `ToeicImportErrors` | [mới] | Lịch sử lỗi từng lần import |
| `ToeicExamSessions` | [sửa] | Thêm `Stopped` vào `Status`; `StoppedAt`, `StoppedByUserId`; `AccessMode` (`AllStudents`/`Restricted`); `ShowAnswersAfterSubmit` bit |
| `ToeicSessionParticipants` | [mới] | `(SessionId, StudentUserId)` unique, FK RESTRICT. Chỉ dùng khi `AccessMode='Restricted'` |
| `ToeicExamAttempts` | [sửa] | Thêm `ScaledScore int NULL` (thang 5–495), `ScoreTableVersion nvarchar(20) NULL`, `GradedAt datetime2 NULL`; index `(Status, DeadlineAt)` cho tiến trình tự nộp bài |
| `ToeicExamVersions`, `ToeicQuestions`, `ToeicQuestionOptions`, `ToeicQuestionAnswerKeys`, `ToeicPassageGroups`, `ToeicPassageDocuments` | [sửa ràng buộc] | Trigger khóa phiên bản đã xuất bản/đã có bài làm; trigger chặn xuất bản khi chưa đủ 4 đáp án + đáp án đúng; unique lọc `(PassageGroupId, PlaceholderKey)` |
| 4 bảng bài làm còn lại, `StudentProfiles`, `ToeicExams` | [có], giữ nguyên | |
| Trigger mới trên `ToeicExamAttempts` | [mới] | Chặn INSERT khi ca thi không `Active` hoặc phiên bản đề không `Published` (đóng điều kiện tranh chấp khi giảng viên vừa ngừng ca) |

## 3. Luồng import và phân phối đề

```mermaid
sequenceDiagram
  actor GV as Giảng viên (Website)
  participant App as ExamImportAppService
  participant FS as App_Data/imports
  participant DB as SQL Server
  participant SV as Mobile qua API
  GV->>App: Upload DOCX
  App->>FS: lưu file gốc
  App->>DB: Import(Uploaded, hash, path) - chặn nếu hash đã Imported
  App->>App: Parse + Validate (không ghi bảng câu hỏi)
  alt có lỗi
    App->>DB: Import=Failed + ToeicImportErrors
    App-->>GV: danh sách lỗi (sửa Word, upload lại)
  else hợp lệ
    App->>DB: Import=ReadyForReview
    App-->>GV: xem trước đề
    GV->>App: Xác nhận import
    App->>DB: 1 TRANSACTION: parse lại từ file gốc, kiểm hash, tạo Exam/Version/Group/Document/Question/Option/AnswerKey, Import=Imported
    App-->>GV: Import thành công (đề Draft)
  end
  GV->>App: Xuất bản (trigger kiểm đủ 4 đáp án + đáp án đúng)
  App->>DB: Version=Published
  SV->>DB: (qua StudentExamAppService) đọc ca thi Active của đề Published
```

## 4. Luồng làm bài và ghi nhận kết quả

```mermaid
sequenceDiagram
  actor SV as Sinh viên (Mobile)
  participant Host as Web.Host API
  participant AM as AttemptManager / GradingManager
  participant DB as SQL Server
  actor GV as Giảng viên (Website)
  SV->>Host: Đăng nhập (TokenAuth, vai trò Student)
  SV->>Host: GetAvailableSessions
  Host->>DB: ca Active trong khung giờ (+ Participants nếu Restricted)
  SV->>Host: StartAttempt(sessionId)
  Host->>AM: kiểm tra ca Active, khung giờ, số lượt, phiên bản Published
  AM->>DB: TRANSACTION: Attempt(InProgress, Deadline=min(Start+Duration, Session.EndAt)) + AttemptQuestions + AttemptOptions (đã hoán vị theo cờ của đề)
  Host-->>SV: câu hỏi theo thứ tự đã phát, KHÔNG có đáp án đúng
  loop khi làm bài
    SV->>Host: SaveAnswer(attemptId, questionId, optionId)
    Host->>DB: upsert AttemptAnswers (chỉ khi InProgress, trước deadline)
  end
  SV->>Host: Submit
  Host->>AM: kiểm tra trạng thái + thời gian
  AM->>DB: TRANSACTION: đối chiếu AnswerKey, ghi IsCorrect, tổng đúng/sai/bỏ trống, RawScore, ScaledScore, GradedAt, Status=Submitted
  Host-->>SV: kết quả của riêng sinh viên đó
  GV->>DB: (StatsAppService) thống kê từ ToeicExamAttempts / ToeicAttemptAnswers
  Note over AM,DB: Hết giờ mà chưa nộp: tiến trình nền ABP (PeriodicBackgroundWorker) tự chấm và đặt AutoSubmitted, dùng index (Status, DeadlineAt)
```

Ngừng ca thi (luồng 4): `Stop` đặt `Status='Stopped'`, `StoppedAt`. `StartAttempt` bị từ chối ở cả `AttemptManager` lẫn trigger DB. Chính sách cho bài đang làm dở cần chốt (mục 7).

## 5. Ánh xạ chức năng ↔ Application Service ↔ dữ liệu

| Chức năng | Nền tảng | Application Service (hiện có / cần thêm) | Bảng dữ liệu |
|---|---|---|---|
| Upload, kiểm tra, xem trước lỗi | Website | `ExamImportAppService` [cần viết lại] | ToeicExamImports, ToeicImportErrors |
| Xác nhận import | Website | `ExamImportAppService.Confirm` [mới] | ToeicExams, Versions, Groups, Documents, Questions, Options, AnswerKeys, Imports |
| Danh sách, tìm, lọc đề | Website | `ExamAppService.GetList` [có] | ToeicExams, ToeicExamVersions |
| Xem trước, sửa câu, hoán vị | Website | `ExamAppService.GetDetail / UpdateQuestion / UpdateShuffle` [có] | Questions, Options, AnswerKeys, Versions |
| Xuất bản, ngừng đề | Website | `ExamAppService.Publish / Deactivate` [có] | ToeicExamVersions |
| Tạo phiên bản mới từ đề đã xuất bản | Website | `ExamAppService.CreateNewVersion` [mới] | Versions và bảng con |
| Quản lý ca thi (lưu, kích hoạt, ngừng) | Website | `ExamSessionAppService` [có, cần thêm `Stopped`, Participants] | ToeicExamSessions, ToeicSessionParticipants |
| Thống kê, dashboard | Website | `StatsAppService` [có] | Attempts, AttemptAnswers, Questions |
| Đăng nhập | Mobile | `TokenAuth` + ABP Identity [có] | AbpUsers, AbpUserRoles |
| Danh sách đề/ca được thi | Mobile | `StudentExamAppService.GetAvailableSessions` [mới] | Sessions, Versions, Participants |
| Bắt đầu thi | Mobile | `StudentExamAppService.StartAttempt` → `AttemptManager` [mới] | Attempts, AttemptQuestions, AttemptOptions |
| Lấy đề đang làm | Mobile | `StudentExamAppService.GetAttempt` [mới] (DTO không chứa AnswerKey) | AttemptQuestions/Options, Questions, Groups, Documents |
| Lưu đáp án | Mobile | `StudentExamAppService.SaveAnswer` [mới] | ToeicAttemptAnswers |
| Nộp bài, chấm điểm | Mobile | `StudentExamAppService.Submit` → `GradingManager` [mới] | Attempts, AttemptAnswers, AnswerKeys |
| Xem kết quả, lịch sử | Mobile | `StudentExamAppService.GetResult / GetHistory` [mới] (chỉ của chính user) | Attempts, AttemptAnswers |
| Hồ sơ | Mobile | `SessionAppService` / `StudentProfileAppService` [mới, nhỏ] | StudentProfiles |

Website và Mobile dùng chung `AttemptManager` và `GradingManager`; không có bản logic thứ hai. Quyền ABP: `Lecturer` có các quyền quản lý đề/ca/thống kê; `Student` chỉ có quyền gọi `StudentExamAppService` và luôn lọc theo `AbpSession.UserId`. Sinh viên không có quyền với `StatsAppService`.

## 6. Kiểm chứng các kịch bản nghiệm thu (trên thiết kế)

| # | Kịch bản | Thiết kế đáp ứng thế nào | Việc DB còn thiếu |
|---|---|---|---|
| 1 | Import DOCX, dữ liệu vào SQL Server | Upload → validate → confirm → 1 transaction ghi các bảng đề, `Import=Imported` | `ToeicExamImports` [sửa], `ToeicImportErrors` [mới], lưu file gốc |
| 2 | Xuất bản, Mobile thấy đề | `Version=Published`; `GetAvailableSessions` lọc theo ca `Active` + `Published` (+ Participants) | `ToeicSessionParticipants`, `AccessMode` |
| 3 | Làm bài, lưu đúng lượt thi | `StartAttempt` tạo Attempt + thứ tự câu/đáp án; `SaveAnswer` ghi `AttemptAnswers` bằng FK kép (câu và đáp án phải thuộc lượt đó) | Đã có (FK kép + trigger khóa sau nộp) |
| 4 | Backend chấm, lưu kết quả | `GradingManager` trong transaction; ghi `IsCorrect`, tổng, `RawScore` | `ScaledScore`, `GradedAt`, `ScoreTableVersion` |
| 5 | Website xem kết quả | `StatsAppService` đọc trực tiếp `Attempts`/`AttemptAnswers`, thay mock | Chỉ cần dữ liệu thật; giữ index hiện có |
| 6 | Ngừng ca, Mobile không tạo lượt mới | `Status='Stopped'`; `AttemptManager` + trigger INSERT Attempt chặn ca không `Active` | `Stopped`, `StoppedAt`, trigger INSERT Attempt |
| 7 | Cập nhật đề, lịch sử vẫn đúng | Sửa nội dung = tạo `VersionNumber` mới; phiên bản cũ bị trigger khóa; Attempt gắn `ExamVersionId` cố định và giữ thứ tự đã phát | Trigger khóa phiên bản, `CreateNewVersion` |

Kết luận: thiết kế hiện tại **chưa** đủ cho kịch bản 1, 2, 4, 6, 7; sau các thay đổi ở mục 2 thì đủ cho cả 7 kịch bản. Kịch bản 3 và 5 đã được cấu trúc hiện tại hỗ trợ.

## 7. Quyết định cần bạn / giảng viên chốt

1. Quy cách Tags (xem `IMPORT-REDESIGN-PROPOSAL.md` mục 2). Parser hiện có là suy đoán.
2. Ai được thi một ca: mọi sinh viên (`AllStudents`) hay danh sách chỉ định (`Restricted`)? Đề xuất hỗ trợ cả hai.
3. Khi ngừng ca: bài đang làm dở (a) tiếp tục đến `DeadlineAt` của chính nó, hay (b) bị nộp tự động ngay? Đề xuất (a); lượt mới luôn bị chặn.
4. Số lượt thi tối đa mỗi sinh viên mỗi ca (hiện `AttemptNumber` cho phép nhiều lượt). Đề xuất 1.
5. Bảng quy đổi số câu đúng → điểm 5–495. Hiện chỉ có số câu đúng; Figma hiển thị `/495`.
6. Sinh viên có xem đáp án đúng sau khi nộp không (`ShowAnswersAfterSubmit`)?
7. Có khóa mọi phiên bản `Published` (sửa = nhân bản phiên bản mới) hay chỉ khóa phiên bản đã có bài làm? Đề xuất khóa mọi bản đã xuất bản.
8. Giai đoạn chuyển đổi: dùng `TOEICDb_v2` rồi chuyển hẳn, hay áp migration lên `TOEICDb` sau khi sao lưu? Dữ liệu thử TR-002 và ca thi thử xử lý thế nào?

## 8. Thứ tự triển khai sau khi được duyệt

Sao lưu `TOEICDb` → tạo `TOEICDb_v2` bằng Migrator → migration bổ sung (không sửa migration cũ) → cập nhật Entity/Configuration/DbContext → mở rộng `verify_schema.sql` → viết `ImportManager`, `AttemptManager`, `GradingManager` + test transaction → viết lại import 3 bước trên Website → thêm `StudentExamAppService` và quyền ABP → cập nhật `HANDOVER.md`, `ERD.md`, `DATABASE-DESIGN.md`, `DBML.dbml`.
