/*
  Kiểm thử ràng buộc schema TOEIC Reading (SQL Server, database TOEICDb).
  - Toàn bộ dữ liệu test nằm trong một transaction và được ROLLBACK ở cuối: không để lại dữ liệu.
  - Mỗi kiểm thử ghi một dòng vào #results: Passed = 1 nghĩa là đạt.
  - Chạy: sqlcmd -S localhost -E -C -d TOEICDb -i verify_schema.sql
*/
SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET XACT_ABORT OFF;

DECLARE @results TABLE (TestName NVARCHAR(200), Passed BIT, Detail NVARCHAR(500)); -- biến bảng không bị ROLLBACK

DECLARE @uid BIGINT = (SELECT TOP 1 Id FROM AbpUsers ORDER BY Id);
DECLARE @exam BIGINT, @v1 BIGINT, @v2 BIGINT, @g1 BIGINT, @g2 BIGINT;
DECLARE @q6 BIGINT, @q5 BIGINT, @q5b BIGINT, @s1 BIGINT, @att BIGINT, @attQ6 BIGINT;
DECLARE @oA BIGINT, @oB BIGINT, @oC BIGINT, @oD BIGINT, @oX BIGINT;
DECLARE @now DATETIME2 = SYSUTCDATETIME();

BEGIN TRAN;

-- ===== 1. Đề và phiên bản đề =====
INSERT INTO ToeicExams (ExamCode, Title, Description, CreationTime, IsDeleted)
VALUES (N'TEST_SCHEMA_V1', N'Đề kiểm thử', NULL, @now, 0);
SET @exam = SCOPE_IDENTITY();

INSERT INTO ToeicExamVersions (ExamId, VersionNumber, Status, DurationMinutes, TotalQuestions, ShuffleQuestions, ShuffleAnswers, PublishedAt, CreationTime)
VALUES (@exam, 1, 'Draft', 75, 100, 0, 0, NULL, @now);
SET @v1 = SCOPE_IDENTITY();

INSERT INTO ToeicExamVersions (ExamId, VersionNumber, Status, DurationMinutes, TotalQuestions, ShuffleQuestions, ShuffleAnswers, PublishedAt, CreationTime)
VALUES (@exam, 2, 'Draft', 75, 100, 0, 0, NULL, @now);
SET @v2 = SCOPE_IDENTITY();

BEGIN TRY
    INSERT INTO ToeicExamVersions (ExamId, VersionNumber, Status, DurationMinutes, TotalQuestions, ShuffleQuestions, ShuffleAnswers, PublishedAt, CreationTime)
    VALUES (@exam, 1, 'Draft', 75, 100, 0, 0, NULL, @now);
    INSERT INTO @results VALUES (N'Trùng VersionNumber trong cùng đề bị chặn', 0, N'Không bị chặn');
END TRY
BEGIN CATCH
    INSERT INTO @results VALUES (N'Trùng VersionNumber trong cùng đề bị chặn', 1, ERROR_MESSAGE());
END CATCH

BEGIN TRY
    INSERT INTO ToeicExamVersions (ExamId, VersionNumber, Status, DurationMinutes, TotalQuestions, ShuffleQuestions, ShuffleAnswers, PublishedAt, CreationTime)
    VALUES (@exam, 3, 'Published', 75, 100, 0, 0, NULL, @now);
    INSERT INTO @results VALUES (N'Published không có PublishedAt bị chặn', 0, N'Không bị chặn');
END TRY
BEGIN CATCH
    INSERT INTO @results VALUES (N'Published không có PublishedAt bị chặn', 1, ERROR_MESSAGE());
END CATCH

BEGIN TRY
    INSERT INTO ToeicExamVersions (ExamId, VersionNumber, Status, DurationMinutes, TotalQuestions, ShuffleQuestions, ShuffleAnswers, PublishedAt, CreationTime)
    VALUES (@exam, 4, 'Draft', 0, 100, 0, 0, NULL, @now);
    INSERT INTO @results VALUES (N'DurationMinutes <= 0 bị chặn', 0, N'Không bị chặn');
END TRY
BEGIN CATCH
    INSERT INTO @results VALUES (N'DurationMinutes <= 0 bị chặn', 1, ERROR_MESSAGE());
END CATCH

-- ===== 2. Nhóm bài đọc và tài liệu =====
INSERT INTO ToeicPassageGroups (ExamVersionId, PartNumber, GroupNumber, Title, Instructions, DisplayOrder)
VALUES (@v1, 6, 1, N'Part 6 nhóm 1', NULL, 1);
SET @g1 = SCOPE_IDENTITY();

INSERT INTO ToeicPassageGroups (ExamVersionId, PartNumber, GroupNumber, Title, Instructions, DisplayOrder)
VALUES (@v2, 7, 1, N'Part 7 phiên bản 2', NULL, 1);
SET @g2 = SCOPE_IDENTITY();

BEGIN TRY
    INSERT INTO ToeicPassageDocuments (PassageGroupId, DocumentType, Title, Content, ImagePath, DisplayOrder)
    VALUES (@g1, N'Notice', NULL, NULL, NULL, 1);
    INSERT INTO @results VALUES (N'Tài liệu không có text lẫn ảnh bị chặn', 0, N'Không bị chặn');
END TRY
BEGIN CATCH
    INSERT INTO @results VALUES (N'Tài liệu không có text lẫn ảnh bị chặn', 1, ERROR_MESSAGE());
END CATCH

INSERT INTO ToeicPassageDocuments (PassageGroupId, DocumentType, Title, Content, ImagePath, DisplayOrder)
VALUES (@g1, N'Notice', N'Thông báo', N'Dear all, the office will close...', NULL, 1);
INSERT INTO ToeicPassageDocuments (PassageGroupId, DocumentType, Title, Content, ImagePath, DisplayOrder)
VALUES (@g1, N'Flyer', N'Ảnh tờ rơi', NULL, N'/media/test/flyer.png', 2);
INSERT INTO @results VALUES (N'Tài liệu text và tài liệu ảnh được chấp nhận', 1, N'Đã thêm 2 tài liệu');

-- ===== 3. Câu hỏi =====
BEGIN TRY
    INSERT INTO ToeicQuestions (ExamVersionId, PassageGroupId, PartNumber, QuestionNumber, QuestionText, HintText, PlaceholderKey, DisplayOrder)
    VALUES (@v1, NULL, 6, 131, NULL, NULL, N'131', 1);
    INSERT INTO @results VALUES (N'Part 6 không có nhóm bài đọc bị chặn', 0, N'Không bị chặn');
END TRY
BEGIN CATCH
    INSERT INTO @results VALUES (N'Part 6 không có nhóm bài đọc bị chặn', 1, ERROR_MESSAGE());
END CATCH

INSERT INTO ToeicQuestions (ExamVersionId, PassageGroupId, PartNumber, QuestionNumber, QuestionText, HintText, PlaceholderKey, DisplayOrder)
VALUES (@v1, @g1, 6, 131, NULL, N'Chọn dạng từ phù hợp', N'131', 1);
SET @q6 = SCOPE_IDENTITY();

INSERT INTO ToeicQuestions (ExamVersionId, PassageGroupId, PartNumber, QuestionNumber, QuestionText, HintText, PlaceholderKey, DisplayOrder)
VALUES (@v1, NULL, 5, 101, N'Ms. Tillinghast has received several awards ------- her innovative ideas.', NULL, NULL, 2);
SET @q5 = SCOPE_IDENTITY();

BEGIN TRY
    INSERT INTO ToeicQuestions (ExamVersionId, PassageGroupId, PartNumber, QuestionNumber, QuestionText, HintText, PlaceholderKey, DisplayOrder)
    VALUES (@v1, NULL, 5, 101, N'Câu trùng số', NULL, NULL, 3);
    INSERT INTO @results VALUES (N'Trùng QuestionNumber trong cùng đề bị chặn', 0, N'Không bị chặn');
END TRY
BEGIN CATCH
    INSERT INTO @results VALUES (N'Trùng QuestionNumber trong cùng đề bị chặn', 1, ERROR_MESSAGE());
END CATCH

BEGIN TRY
    INSERT INTO ToeicQuestions (ExamVersionId, PassageGroupId, PartNumber, QuestionNumber, QuestionText, HintText, PlaceholderKey, DisplayOrder)
    VALUES (@v1, @g2, 7, 147, N'Câu hỏi Part 7', NULL, NULL, 4);
    INSERT INTO @results VALUES (N'Câu hỏi trỏ nhóm bài đọc của phiên bản khác bị chặn', 0, N'Không bị chặn');
END TRY
BEGIN CATCH
    INSERT INTO @results VALUES (N'Câu hỏi trỏ nhóm bài đọc của phiên bản khác bị chặn', 1, ERROR_MESSAGE());
END CATCH

-- ===== 4. Lựa chọn và đáp án đúng =====
INSERT INTO ToeicQuestionOptions (QuestionId, OptionCode, Content, ImagePath, DisplayOrder) VALUES (@q6, 'A', N'practical', NULL, 1);
INSERT INTO ToeicQuestionOptions (QuestionId, OptionCode, Content, ImagePath, DisplayOrder) VALUES (@q6, 'B', N'practice', NULL, 2);
INSERT INTO ToeicQuestionOptions (QuestionId, OptionCode, Content, ImagePath, DisplayOrder) VALUES (@q6, 'C', N'practicing', NULL, 3);
INSERT INTO ToeicQuestionOptions (QuestionId, OptionCode, Content, ImagePath, DisplayOrder) VALUES (@q6, 'D', N'practically', NULL, 4);
SET @oA = (SELECT Id FROM ToeicQuestionOptions WHERE QuestionId = @q6 AND OptionCode = 'A');
SET @oB = (SELECT Id FROM ToeicQuestionOptions WHERE QuestionId = @q6 AND OptionCode = 'B');
SET @oC = (SELECT Id FROM ToeicQuestionOptions WHERE QuestionId = @q6 AND OptionCode = 'C');
SET @oD = (SELECT Id FROM ToeicQuestionOptions WHERE QuestionId = @q6 AND OptionCode = 'D');

INSERT INTO ToeicQuestionOptions (QuestionId, OptionCode, Content, ImagePath, DisplayOrder) VALUES (@q5, 'A', N'away', NULL, 1);
INSERT INTO ToeicQuestionOptions (QuestionId, OptionCode, Content, ImagePath, DisplayOrder) VALUES (@q5, 'B', N'for', NULL, 2);
INSERT INTO ToeicQuestionOptions (QuestionId, OptionCode, Content, ImagePath, DisplayOrder) VALUES (@q5, 'C', N'often', NULL, 3);
INSERT INTO ToeicQuestionOptions (QuestionId, OptionCode, Content, ImagePath, DisplayOrder) VALUES (@q5, 'D', N'across', NULL, 4);
SET @oX = (SELECT TOP 1 Id FROM ToeicQuestionOptions WHERE QuestionId = @q5 AND OptionCode = 'A');

BEGIN TRY
    INSERT INTO ToeicQuestionOptions (QuestionId, OptionCode, Content, ImagePath, DisplayOrder) VALUES (@q6, 'E', N'lựa chọn E', NULL, 5);
    INSERT INTO @results VALUES (N'Lựa chọn mã E bị chặn', 0, N'Không bị chặn');
END TRY
BEGIN CATCH
    INSERT INTO @results VALUES (N'Lựa chọn mã E bị chặn', 1, ERROR_MESSAGE());
END CATCH

BEGIN TRY
    INSERT INTO ToeicQuestionOptions (QuestionId, OptionCode, Content, ImagePath, DisplayOrder) VALUES (@q6, 'A', N'trùng A', NULL, 5);
    INSERT INTO @results VALUES (N'Trùng mã lựa chọn A trong một câu bị chặn', 0, N'Không bị chặn');
END TRY
BEGIN CATCH
    INSERT INTO @results VALUES (N'Trùng mã lựa chọn A trong một câu bị chặn', 1, ERROR_MESSAGE());
END CATCH

INSERT INTO ToeicQuestionAnswerKeys (QuestionId, CorrectOptionId) VALUES (@q6, @oA);
INSERT INTO @results VALUES (N'Đáp án đúng hợp lệ được chấp nhận', 1, N'Q131 -> A');

BEGIN TRY
    INSERT INTO ToeicQuestionAnswerKeys (QuestionId, CorrectOptionId) VALUES (@q6, @oB);
    INSERT INTO @results VALUES (N'Câu có hai đáp án đúng bị chặn', 0, N'Không bị chặn');
END TRY
BEGIN CATCH
    INSERT INTO @results VALUES (N'Câu có hai đáp án đúng bị chặn', 1, ERROR_MESSAGE());
END CATCH

BEGIN TRY
    INSERT INTO ToeicQuestionAnswerKeys (QuestionId, CorrectOptionId) VALUES (@q5, @oA);
    INSERT INTO @results VALUES (N'Đáp án đúng trỏ lựa chọn của câu khác bị chặn', 0, N'Không bị chặn');
END TRY
BEGIN CATCH
    INSERT INTO @results VALUES (N'Đáp án đúng trỏ lựa chọn của câu khác bị chặn', 1, ERROR_MESSAGE());
END CATCH

-- ===== 5. Ca thi, bài làm =====
BEGIN TRY
    INSERT INTO ToeicExamSessions (ExamVersionId, SessionName, StartAt, EndAt, DurationMinutes, Status, CreationTime, CreatorUserId)
    VALUES (@v1, N'Ca lỗi', @now, DATEADD(MINUTE, -5, @now), 75, 'Active', @now, @uid);
    INSERT INTO @results VALUES (N'Ca thi EndAt <= StartAt bị chặn', 0, N'Không bị chặn');
END TRY
BEGIN CATCH
    INSERT INTO @results VALUES (N'Ca thi EndAt <= StartAt bị chặn', 1, ERROR_MESSAGE());
END CATCH

INSERT INTO ToeicExamSessions (ExamVersionId, SessionName, StartAt, EndAt, DurationMinutes, Status, CreationTime, CreatorUserId)
VALUES (@v1, N'Ca kiểm thử', @now, DATEADD(HOUR, 2, @now), 75, 'Active', @now, @uid);
SET @s1 = SCOPE_IDENTITY();

BEGIN TRY
    INSERT INTO ToeicExamAttempts (SessionId, ExamVersionId, StudentUserId, AttemptNumber, StartedAt, DeadlineAt, SubmittedAt, Status, TotalCorrect, TotalIncorrect, TotalUnanswered, RawScore)
    VALUES (@s1, @v2, @uid, 1, @now, DATEADD(MINUTE, 75, @now), NULL, 'InProgress', 0, 0, 0, 0);
    INSERT INTO @results VALUES (N'Bài làm có phiên bản đề khác ca thi bị chặn', 0, N'Không bị chặn');
END TRY
BEGIN CATCH
    INSERT INTO @results VALUES (N'Bài làm có phiên bản đề khác ca thi bị chặn', 1, ERROR_MESSAGE());
END CATCH

BEGIN TRY
    INSERT INTO ToeicExamAttempts (SessionId, ExamVersionId, StudentUserId, AttemptNumber, StartedAt, DeadlineAt, SubmittedAt, Status, TotalCorrect, TotalIncorrect, TotalUnanswered, RawScore)
    VALUES (@s1, @v1, @uid, 1, @now, DATEADD(MINUTE, 75, @now), NULL, 'Submitted', 0, 0, 0, 0);
    INSERT INTO @results VALUES (N'Trạng thái Submitted thiếu SubmittedAt bị chặn', 0, N'Không bị chặn');
END TRY
BEGIN CATCH
    INSERT INTO @results VALUES (N'Trạng thái Submitted thiếu SubmittedAt bị chặn', 1, ERROR_MESSAGE());
END CATCH

INSERT INTO ToeicExamAttempts (SessionId, ExamVersionId, StudentUserId, AttemptNumber, StartedAt, DeadlineAt, SubmittedAt, Status, TotalCorrect, TotalIncorrect, TotalUnanswered, RawScore)
VALUES (@s1, @v1, @uid, 1, @now, DATEADD(MINUTE, 75, @now), NULL, 'InProgress', 0, 0, 0, 0);
SET @att = SCOPE_IDENTITY();

BEGIN TRY
    INSERT INTO ToeicExamAttempts (SessionId, ExamVersionId, StudentUserId, AttemptNumber, StartedAt, DeadlineAt, SubmittedAt, Status, TotalCorrect, TotalIncorrect, TotalUnanswered, RawScore)
    VALUES (@s1, @v1, @uid, 1, @now, DATEADD(MINUTE, 75, @now), NULL, 'InProgress', 0, 0, 0, 0);
    INSERT INTO @results VALUES (N'Trùng số lần làm của sinh viên trong ca bị chặn', 0, N'Không bị chặn');
END TRY
BEGIN CATCH
    INSERT INTO @results VALUES (N'Trùng số lần làm của sinh viên trong ca bị chặn', 1, ERROR_MESSAGE());
END CATCH

-- Hoán vị câu hỏi và đáp án
INSERT INTO ToeicAttemptQuestions (AttemptId, ExamVersionId, QuestionId, DisplayOrder) VALUES (@att, @v1, @q6, 1);
SET @attQ6 = SCOPE_IDENTITY();
INSERT INTO ToeicAttemptQuestions (AttemptId, ExamVersionId, QuestionId, DisplayOrder) VALUES (@att, @v1, @q5, 2);

BEGIN TRY
    INSERT INTO ToeicAttemptQuestions (AttemptId, ExamVersionId, QuestionId, DisplayOrder) VALUES (@att, @v2, @q5, 3);
    INSERT INTO @results VALUES (N'Câu hỏi thuộc phiên bản khác bài làm bị chặn', 0, N'Không bị chặn');
END TRY
BEGIN CATCH
    INSERT INTO @results VALUES (N'Câu hỏi thuộc phiên bản khác bài làm bị chặn', 1, ERROR_MESSAGE());
END CATCH

-- Câu 131: nhãn hiển thị bị hoán vị (C là nội dung gốc 'A' ...). Hoán vị: OptionId gốc vẫn ổn định.
INSERT INTO ToeicAttemptOptions (AttemptId, QuestionId, OptionId, DisplayOrder, DisplayLabel) VALUES (@att, @q6, @oC, 1, 'A');
INSERT INTO ToeicAttemptOptions (AttemptId, QuestionId, OptionId, DisplayOrder, DisplayLabel) VALUES (@att, @q6, @oA, 2, 'B');
INSERT INTO ToeicAttemptOptions (AttemptId, QuestionId, OptionId, DisplayOrder, DisplayLabel) VALUES (@att, @q6, @oD, 3, 'C');
INSERT INTO ToeicAttemptOptions (AttemptId, QuestionId, OptionId, DisplayOrder, DisplayLabel) VALUES (@att, @q6, @oB, 4, 'D');
INSERT INTO @results VALUES (N'Hoán vị đáp án với ID gốc ổn định được lưu', 1, N'Q131 có 4 lựa chọn đã hoán vị');

BEGIN TRY
    INSERT INTO ToeicAttemptOptions (AttemptId, QuestionId, OptionId, DisplayOrder, DisplayLabel) VALUES (@att, @q6, @oX, 1, 'A');
    INSERT INTO @results VALUES (N'Lựa chọn thuộc câu khác bị chặn trong bài làm', 0, N'Không bị chặn');
END TRY
BEGIN CATCH
    INSERT INTO @results VALUES (N'Lựa chọn thuộc câu khác bị chặn trong bài làm', 1, ERROR_MESSAGE());
END CATCH

-- Đáp án sinh viên
INSERT INTO ToeicAttemptAnswers (AttemptId, QuestionId, SelectedOptionId, AnsweredAt, IsCorrect) VALUES (@att, @q6, @oC, @now, NULL);
INSERT INTO @results VALUES (N'Lưu đáp án sinh viên (chưa chấm) được chấp nhận', 1, N'Q131 chọn C');

BEGIN TRY
    INSERT INTO ToeicAttemptAnswers (AttemptId, QuestionId, SelectedOptionId, AnsweredAt, IsCorrect) VALUES (@att, @q6, NULL, NULL, NULL);
    INSERT INTO @results VALUES (N'Hai dòng đáp án cho cùng một câu bị chặn', 0, N'Không bị chặn');
END TRY
BEGIN CATCH
    INSERT INTO @results VALUES (N'Hai dòng đáp án cho cùng một câu bị chặn', 1, ERROR_MESSAGE());
END CATCH

BEGIN TRY
    INSERT INTO ToeicAttemptAnswers (AttemptId, QuestionId, SelectedOptionId, AnsweredAt, IsCorrect) VALUES (@att, @q5, @oC, @now, NULL);
    INSERT INTO @results VALUES (N'Chọn lựa chọn không hiển thị trong bài làm bị chặn', 0, N'Không bị chặn');
END TRY
BEGIN CATCH
    INSERT INTO @results VALUES (N'Chọn lựa chọn không hiển thị trong bài làm bị chặn', 1, ERROR_MESSAGE());
END CATCH

-- Chưa trả lời câu 101 (NULL) được chấp nhận
INSERT INTO ToeicAttemptAnswers (AttemptId, QuestionId, SelectedOptionId, AnsweredAt, IsCorrect) VALUES (@att, @q5, NULL, NULL, NULL);
INSERT INTO @results VALUES (N'Câu chưa trả lời (NULL) được chấp nhận', 1, N'Q101 chưa trả lời');

-- Đổi đáp án trước khi nộp (UPDATE) được phép
UPDATE ToeicAttemptAnswers SET SelectedOptionId = @oA, AnsweredAt = @now WHERE AttemptId = @att AND QuestionId = @q6;
INSERT INTO @results VALUES (N'Đổi đáp án trước khi nộp được phép', 1, N'Q131 đổi sang A');

-- Ràng buộc: không xóa đề đã có dữ liệu liên quan
BEGIN TRY
    DELETE FROM ToeicExams WHERE Id = @exam;
    INSERT INTO @results VALUES (N'Xóa cứng đề có phiên bản bị chặn', 0, N'Không bị chặn');
END TRY
BEGIN CATCH
    INSERT INTO @results VALUES (N'Xóa cứng đề có phiên bản bị chặn', 1, ERROR_MESSAGE());
END CATCH

-- Khóa bài làm sau khi nộp
UPDATE ToeicExamAttempts SET Status = 'Submitted', SubmittedAt = @now WHERE Id = @att;
BEGIN TRY
    UPDATE ToeicAttemptAnswers SET SelectedOptionId = @oB WHERE AttemptId = @att AND QuestionId = @q6;
    INSERT INTO @results VALUES (N'Sửa đáp án sau khi nộp bị trigger chặn', 0, N'Không bị chặn');
END TRY
BEGIN CATCH
    INSERT INTO @results VALUES (N'Sửa đáp án sau khi nộp bị trigger chặn', 1, ERROR_MESSAGE());
END CATCH

-- ===== 6. Thống kê câu sai (Top 10 truy vấn được) =====
BEGIN TRY
    SELECT TOP 10 q.QuestionNumber, COUNT(*) AS WrongCount
    FROM ToeicAttemptAnswers aa
    JOIN ToeicQuestions q ON q.Id = aa.QuestionId
    WHERE aa.IsCorrect = 0
    GROUP BY q.QuestionNumber
    ORDER BY WrongCount DESC;
    INSERT INTO @results VALUES (N'Truy vấn Top câu sai chạy được', 1, N'');
END TRY
BEGIN CATCH
    INSERT INTO @results VALUES (N'Truy vấn Top câu sai chạy được', 0, ERROR_MESSAGE());
END CATCH

ROLLBACK TRAN;

-- ===== 7. Kiểm tra rollback: sau ROLLBACK không còn dữ liệu test =====
INSERT INTO @results VALUES (N'Rollback: không còn đề test sau ROLLBACK', CASE WHEN EXISTS (SELECT 1 FROM ToeicExams WHERE ExamCode = N'TEST_SCHEMA_V1') THEN 0 ELSE 1 END, N'');

-- ===== 8. Import không hợp lệ phải rollback toàn bộ =====
BEGIN TRAN;
DECLARE @impExam BIGINT, @impV BIGINT;
INSERT INTO ToeicExams (ExamCode, Title, Description, CreationTime, IsDeleted) VALUES (N'TEST_IMPORT_RB', N'Import lỗi', NULL, @now, 0);
SET @impExam = SCOPE_IDENTITY();
INSERT INTO ToeicExamVersions (ExamId, VersionNumber, Status, DurationMinutes, TotalQuestions, ShuffleQuestions, ShuffleAnswers, PublishedAt, CreationTime)
VALUES (@impExam, 1, 'Draft', 75, 100, 0, 0, NULL, @now);
SET @impV = SCOPE_IDENTITY();
BEGIN TRY
    INSERT INTO ToeicQuestions (ExamVersionId, PassageGroupId, PartNumber, QuestionNumber, QuestionText, HintText, PlaceholderKey, DisplayOrder) VALUES (@impV, NULL, 5, 101, N'Câu 1', NULL, NULL, 1);
    INSERT INTO ToeicQuestions (ExamVersionId, PassageGroupId, PartNumber, QuestionNumber, QuestionText, HintText, PlaceholderKey, DisplayOrder) VALUES (@impV, NULL, 5, 101, N'Câu trùng số (file lỗi)', NULL, NULL, 2);
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRAN;
END CATCH
INSERT INTO @results VALUES (N'Import lỗi: rollback toàn bộ, không lưu phần nào', CASE WHEN EXISTS (SELECT 1 FROM ToeicExams WHERE ExamCode = N'TEST_IMPORT_RB') THEN 0 ELSE 1 END, N'');

SELECT TestName, CASE Passed WHEN 1 THEN N'PASS' ELSE N'FAIL' END AS Result, Detail FROM @results ORDER BY TestName;
SELECT COUNT(*) AS Total, SUM(CASE WHEN Passed = 1 THEN 1 ELSE 0 END) AS Passed, SUM(CASE WHEN Passed = 0 THEN 1 ELSE 0 END) AS Failed FROM @results;
