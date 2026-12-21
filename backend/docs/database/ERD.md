# ERD - Cơ sở dữ liệu TOEIC Reading

Sơ đồ ERD của các bảng nghiệp vụ TOEIC. Bảng tài khoản dùng hệ thống ABP có sẵn (`AbpUsers`), không tạo lại Users/Roles.

Ký hiệu cardinality (Mermaid): `||` = đúng 1, `o|` = 0..1, `o{` = 0..N, `|{` = 1..N.

Các khóa kép (composite FK) đảm bảo toàn vẹn chéo bảng không thể hiện đầy đủ trong Mermaid. Xem mục **Ràng buộc khóa kép** bên dưới và file `DBML.dbml`.

## 1. Sơ đồ tổng quan

```mermaid
erDiagram
    %% ---------- Nhóm A: Người dùng (ABP) ----------
    AbpUsers ||--o| StudentProfiles : "1-1 hồ sơ sinh viên"

    %% ---------- Nhóm B/C/D: Đề, bài đọc, câu hỏi, đáp án ----------
    ToeicExams ||--o{ ToeicExamVersions : "1-N phiên bản"
    ToeicExamVersions ||--o{ ToeicPassageGroups : "1-N nhóm bài đọc"
    ToeicPassageGroups ||--o{ ToeicPassageDocuments : "1-N tài liệu"
    ToeicExamVersions ||--o{ ToeicQuestions : "1-N câu hỏi"
    ToeicPassageGroups |o--o{ ToeicQuestions : "0..N câu (Part 6/7 bắt buộc)"
    ToeicQuestions ||--o{ ToeicQuestionOptions : "1-N lựa chọn (đúng 4)"
    ToeicQuestions ||--o| ToeicQuestionAnswerKeys : "1-1 đáp án đúng"
    ToeicQuestionOptions |o--o| ToeicQuestionAnswerKeys : "đáp án đúng là 1 lựa chọn"

    %% ---------- Nhóm E: Import Word ----------
    ToeicExamVersions ||--o{ ToeicExamImports : "1-N lần import"
    AbpUsers ||--o{ ToeicExamImports : "người import"

    %% ---------- Nhóm F: Ca thi ----------
    ToeicExamVersions ||--o{ ToeicExamSessions : "1-N ca thi"
    AbpUsers ||--o{ ToeicExamSessions : "người tạo ca (CreatorUserId, không FK)"

    %% ---------- Nhóm G: Bài làm ----------
    ToeicExamSessions ||--o{ ToeicExamAttempts : "1-N bài làm"
    AbpUsers ||--o{ ToeicExamAttempts : "sinh viên làm bài"

    %% ---------- Nhóm H: Hoán vị và đáp án sinh viên ----------
    ToeicExamAttempts ||--o{ ToeicAttemptQuestions : "thứ tự câu"
    ToeicQuestions ||--o{ ToeicAttemptQuestions : "câu trong bài làm"
    ToeicAttemptQuestions ||--o{ ToeicAttemptOptions : "thứ tự đáp án"
    ToeicQuestionOptions ||--o{ ToeicAttemptOptions : "lựa chọn gốc"
    ToeicExamAttempts ||--o{ ToeicAttemptAnswers : "đáp án sinh viên"
    ToeicQuestions ||--o{ ToeicAttemptAnswers : "câu được trả lời"
    ToeicAttemptOptions |o--o{ ToeicAttemptAnswers : "lựa chọn đã chọn"

    StudentProfiles {
        bigint Id PK
        bigint UserId FK "UNIQUE -> AbpUsers"
        nvarchar StudentCode "UNIQUE"
        nvarchar ClassName
        datetime2 CreationTime
        bigint CreatorUserId
    }
    ToeicExams {
        bigint Id PK
        nvarchar ExamCode "UNIQUE khi IsDeleted=0"
        nvarchar Title
        nvarchar Description
        bit IsDeleted
    }
    ToeicExamVersions {
        bigint Id PK
        bigint ExamId FK
        int VersionNumber "UNIQUE (ExamId, VersionNumber)"
        nvarchar Status "Draft | Published | Archived"
        int DurationMinutes "mặc định 75"
        int TotalQuestions "mặc định 100"
        bit ShuffleQuestions
        bit ShuffleAnswers
        datetime2 PublishedAt
    }
    ToeicPassageGroups {
        bigint Id PK
        bigint ExamVersionId FK
        int PartNumber "5 | 6 | 7"
        int GroupNumber
        nvarchar Title
        nvarchar Instructions
        int DisplayOrder
    }
    ToeicPassageDocuments {
        bigint Id PK
        bigint PassageGroupId FK
        nvarchar DocumentType
        nvarchar Title
        nvarchar_max Content
        nvarchar ImagePath
        int DisplayOrder
    }
    ToeicQuestions {
        bigint Id PK
        bigint ExamVersionId FK
        bigint PassageGroupId FK "nullable (Part 5)"
        int PartNumber
        int QuestionNumber "UNIQUE trong phiên bản"
        nvarchar QuestionText
        nvarchar HintText
        nvarchar PlaceholderKey
        int DisplayOrder
    }
    ToeicQuestionOptions {
        bigint Id PK
        bigint QuestionId FK
        nchar OptionCode "A | B | C | D"
        nvarchar Content
        nvarchar ImagePath
        int DisplayOrder
    }
    ToeicQuestionAnswerKeys {
        bigint Id PK
        bigint QuestionId FK "UNIQUE (1-1)"
        bigint CorrectOptionId FK
    }
    ToeicExamImports {
        bigint Id PK
        bigint ExamVersionId FK
        nvarchar OriginalFileName
        nchar FileHash "SHA-256, 64 ký tự"
        bigint ImportedByUserId FK
        datetime2 ImportedAt
        nvarchar ParserVersion
    }
    ToeicExamSessions {
        bigint Id PK
        bigint ExamVersionId FK
        nvarchar SessionName
        datetime2 StartAt
        datetime2 EndAt
        int DurationMinutes
        nvarchar Status "Draft | Scheduled | Active | Closed"
        bigint CreatorUserId
    }
    ToeicExamAttempts {
        bigint Id PK
        bigint SessionId FK
        bigint ExamVersionId FK "khớp ca thi"
        bigint StudentUserId FK
        int AttemptNumber
        datetime2 StartedAt
        datetime2 DeadlineAt
        datetime2 SubmittedAt
        nvarchar Status "InProgress | Submitted | AutoSubmitted"
        int TotalCorrect
        int TotalIncorrect
        int TotalUnanswered
        decimal RawScore "(6,2)"
    }
    ToeicAttemptQuestions {
        bigint Id PK
        bigint AttemptId FK
        bigint ExamVersionId FK
        bigint QuestionId FK
        int DisplayOrder
    }
    ToeicAttemptOptions {
        bigint Id PK
        bigint AttemptId FK
        bigint QuestionId FK
        bigint OptionId FK
        int DisplayOrder
        nchar DisplayLabel "A-D sau hoán vị"
    }
    ToeicAttemptAnswers {
        bigint Id PK
        bigint AttemptId FK
        bigint QuestionId FK
        bigint SelectedOptionId FK "nullable"
        datetime2 AnsweredAt
        bit IsCorrect "NULL trước khi chấm"
    }
```

## 2. Phân nhóm

| Nhóm | Bảng | Mục đích |
|---|---|---|
| A. Người dùng | `StudentProfiles` (+ `AbpUsers` có sẵn) | Hồ sơ sinh viên gắn tài khoản ABP |
| B. Đề thi | `ToeicExams`, `ToeicExamVersions` | Đề và các phiên bản đề |
| C. Bài đọc & câu hỏi | `ToeicPassageGroups`, `ToeicPassageDocuments`, `ToeicQuestions` | Part 5/6/7, nhóm bài đọc nhiều tài liệu |
| D. Đáp án | `ToeicQuestionOptions`, `ToeicQuestionAnswerKeys` | Lựa chọn A-D và đáp án đúng |
| E. Import Word | `ToeicExamImports` | Metadata của file DOCX đã xác thực |
| F. Ca thi | `ToeicExamSessions` | Ca thi gắn đúng một phiên bản đề |
| G. Bài làm | `ToeicExamAttempts`, `ToeicAttemptAnswers` | Bài làm và đáp án sinh viên |
| H. Hoán vị | `ToeicAttemptQuestions`, `ToeicAttemptOptions` | Thứ tự câu/đáp án thực tế của từng lượt thi |

## 3. Ràng buộc khóa kép (composite FK)

Các ràng buộc sau dùng FK nhiều cột để không thể sai nghiệp vụ chéo bảng:

| Bảng con | Cột | Tham chiếu | Ý nghĩa |
|---|---|---|---|
| `ToeicQuestions` | `(PassageGroupId, ExamVersionId)` | `ToeicPassageGroups (Id, ExamVersionId)` | Nhóm bài đọc phải cùng phiên bản đề |
| `ToeicQuestionAnswerKeys` | `(CorrectOptionId, QuestionId)` | `ToeicQuestionOptions (Id, QuestionId)` | Đáp án đúng phải là lựa chọn của chính câu đó |
| `ToeicExamAttempts` | `(SessionId, ExamVersionId)` | `ToeicExamSessions (Id, ExamVersionId)` | Bài làm dùng đúng phiên bản của ca thi |
| `ToeicAttemptQuestions` | `(AttemptId, ExamVersionId)` | `ToeicExamAttempts (Id, ExamVersionId)` | Câu trong bài làm thuộc đúng phiên bản |
| `ToeicAttemptQuestions` | `(QuestionId, ExamVersionId)` | `ToeicQuestions (Id, ExamVersionId)` | Câu hỏi thuộc đúng phiên bản |
| `ToeicAttemptOptions` | `(AttemptId, QuestionId)` | `ToeicAttemptQuestions (AttemptId, QuestionId)` | Lựa chọn chỉ thuộc câu có trong bài làm |
| `ToeicAttemptOptions` | `(OptionId, QuestionId)` | `ToeicQuestionOptions (Id, QuestionId)` | Lựa chọn gốc đúng câu hỏi |
| `ToeicAttemptAnswers` | `(AttemptId, QuestionId)` | `ToeicAttemptQuestions (AttemptId, QuestionId)` | Đáp án chỉ cho câu trong bài làm |
| `ToeicAttemptAnswers` | `(AttemptId, QuestionId, SelectedOptionId)` | `ToeicAttemptOptions (AttemptId, QuestionId, OptionId)` | Đã chọn phải là lựa chọn đã hiển thị trong chính lượt thi đó |

## 4. Xem thêm

- Mô tả chi tiết từng cột và ràng buộc: [DATABASE-DESIGN.md](DATABASE-DESIGN.md)
- Source DBML để mở trên dbdiagram.io: [DBML.dbml](DBML.dbml)
- Các quyết định thiết kế: [DATABASE-DECISIONS.md](DATABASE-DECISIONS.md)
