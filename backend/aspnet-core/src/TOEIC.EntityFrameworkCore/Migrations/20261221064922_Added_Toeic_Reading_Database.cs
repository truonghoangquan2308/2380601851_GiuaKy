using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TOEIC.Migrations
{
    /// <inheritdoc />
    public partial class Added_Toeic_Reading_Database : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "StudentProfiles",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<long>(type: "bigint", nullable: false),
                    StudentCode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ClassName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentProfiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentProfiles_AbpUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AbpUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ToeicExams",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExamCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true),
                    LastModificationTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifierUserId = table.Column<long>(type: "bigint", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletionTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeleterUserId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicExams", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ToeicExamVersions",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExamId = table.Column<long>(type: "bigint", nullable: false),
                    VersionNumber = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValueSql: "'Draft'"),
                    DurationMinutes = table.Column<int>(type: "int", nullable: false, defaultValue: 75),
                    TotalQuestions = table.Column<int>(type: "int", nullable: false, defaultValue: 100),
                    ShuffleQuestions = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    ShuffleAnswers = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    PublishedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicExamVersions", x => x.Id);
                    table.CheckConstraint("CK_ToeicExamVersions_Duration", "[DurationMinutes] > 0");
                    table.CheckConstraint("CK_ToeicExamVersions_PublishedAt", "([Status] = 'Draft' AND [PublishedAt] IS NULL) OR ([Status] IN ('Published','Archived') AND [PublishedAt] IS NOT NULL)");
                    table.CheckConstraint("CK_ToeicExamVersions_Status", "[Status] IN ('Draft','Published','Archived')");
                    table.CheckConstraint("CK_ToeicExamVersions_TotalQuestions", "[TotalQuestions] > 0");
                    table.CheckConstraint("CK_ToeicExamVersions_VersionNumber", "[VersionNumber] > 0");
                    table.ForeignKey(
                        name: "FK_ToeicExamVersions_ToeicExams_ExamId",
                        column: x => x.ExamId,
                        principalTable: "ToeicExams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ToeicExamImports",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExamVersionId = table.Column<long>(type: "bigint", nullable: false),
                    OriginalFileName = table.Column<string>(type: "nvarchar(260)", maxLength: 260, nullable: false),
                    FileHash = table.Column<string>(type: "nchar(64)", nullable: false),
                    ImportedByUserId = table.Column<long>(type: "bigint", nullable: false),
                    ImportedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ParserVersion = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicExamImports", x => x.Id);
                    table.CheckConstraint("CK_ToeicExamImports_Hash", "LEN([FileHash]) = 64");
                    table.ForeignKey(
                        name: "FK_ToeicExamImports_AbpUsers_ImportedByUserId",
                        column: x => x.ImportedByUserId,
                        principalTable: "AbpUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ToeicExamImports_ToeicExamVersions_ExamVersionId",
                        column: x => x.ExamVersionId,
                        principalTable: "ToeicExamVersions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ToeicExamSessions",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExamVersionId = table.Column<long>(type: "bigint", nullable: false),
                    SessionName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    StartAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DurationMinutes = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValueSql: "'Draft'"),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorUserId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicExamSessions", x => x.Id);
                    table.UniqueConstraint("AK_ToeicExamSessions_Id_Exam", x => new { x.Id, x.ExamVersionId });
                    table.CheckConstraint("CK_ToeicExamSessions_Duration", "[DurationMinutes] > 0");
                    table.CheckConstraint("CK_ToeicExamSessions_Status", "[Status] IN ('Draft','Scheduled','Active','Closed')");
                    table.CheckConstraint("CK_ToeicExamSessions_Time", "[EndAt] > [StartAt]");
                    table.ForeignKey(
                        name: "FK_ToeicExamSessions_ToeicExamVersions_ExamVersionId",
                        column: x => x.ExamVersionId,
                        principalTable: "ToeicExamVersions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ToeicPassageGroups",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExamVersionId = table.Column<long>(type: "bigint", nullable: false),
                    PartNumber = table.Column<int>(type: "int", nullable: false),
                    GroupNumber = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Instructions = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicPassageGroups", x => x.Id);
                    table.UniqueConstraint("AK_ToeicPassageGroups_Id_Exam", x => new { x.Id, x.ExamVersionId });
                    table.CheckConstraint("CK_ToeicPassageGroups_GroupNumber", "[GroupNumber] > 0");
                    table.CheckConstraint("CK_ToeicPassageGroups_Part", "[PartNumber] IN (5,6,7)");
                    table.ForeignKey(
                        name: "FK_ToeicPassageGroups_ToeicExamVersions_ExamVersionId",
                        column: x => x.ExamVersionId,
                        principalTable: "ToeicExamVersions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ToeicExamAttempts",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SessionId = table.Column<long>(type: "bigint", nullable: false),
                    ExamVersionId = table.Column<long>(type: "bigint", nullable: false),
                    StudentUserId = table.Column<long>(type: "bigint", nullable: false),
                    AttemptNumber = table.Column<int>(type: "int", nullable: false),
                    StartedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeadlineAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SubmittedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    TotalCorrect = table.Column<int>(type: "int", nullable: false),
                    TotalIncorrect = table.Column<int>(type: "int", nullable: false),
                    TotalUnanswered = table.Column<int>(type: "int", nullable: false),
                    RawScore = table.Column<decimal>(type: "decimal(6,2)", precision: 6, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicExamAttempts", x => x.Id);
                    table.UniqueConstraint("AK_ToeicExamAttempts_Id_Exam", x => new { x.Id, x.ExamVersionId });
                    table.CheckConstraint("CK_ToeicExamAttempts_AttemptNumber", "[AttemptNumber] > 0");
                    table.CheckConstraint("CK_ToeicExamAttempts_Counts", "[TotalCorrect] >= 0 AND [TotalIncorrect] >= 0 AND [TotalUnanswered] >= 0");
                    table.CheckConstraint("CK_ToeicExamAttempts_Deadline", "[DeadlineAt] > [StartedAt]");
                    table.CheckConstraint("CK_ToeicExamAttempts_RawScore", "[RawScore] >= 0");
                    table.CheckConstraint("CK_ToeicExamAttempts_Status", "[Status] IN ('InProgress','Submitted','AutoSubmitted')");
                    table.CheckConstraint("CK_ToeicExamAttempts_Submitted", "([Status] = 'InProgress' AND [SubmittedAt] IS NULL) OR ([Status] <> 'InProgress' AND [SubmittedAt] IS NOT NULL)");
                    table.ForeignKey(
                        name: "FK_ToeicExamAttempts_AbpUsers_StudentUserId",
                        column: x => x.StudentUserId,
                        principalTable: "AbpUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ToeicExamAttempts_ToeicExamSessions_SessionId_ExamVersionId",
                        columns: x => new { x.SessionId, x.ExamVersionId },
                        principalTable: "ToeicExamSessions",
                        principalColumns: new[] { "Id", "ExamVersionId" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ToeicExamAttempts_ToeicExamVersions_ExamVersionId",
                        column: x => x.ExamVersionId,
                        principalTable: "ToeicExamVersions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ToeicPassageDocuments",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PassageGroupId = table.Column<long>(type: "bigint", nullable: false),
                    DocumentType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Title = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImagePath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicPassageDocuments", x => x.Id);
                    table.CheckConstraint("CK_ToeicPassageDocuments_Content", "[Content] IS NOT NULL OR [ImagePath] IS NOT NULL");
                    table.ForeignKey(
                        name: "FK_ToeicPassageDocuments_ToeicPassageGroups_PassageGroupId",
                        column: x => x.PassageGroupId,
                        principalTable: "ToeicPassageGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ToeicQuestions",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExamVersionId = table.Column<long>(type: "bigint", nullable: false),
                    PassageGroupId = table.Column<long>(type: "bigint", nullable: true),
                    PartNumber = table.Column<int>(type: "int", nullable: false),
                    QuestionNumber = table.Column<int>(type: "int", nullable: false),
                    QuestionText = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    HintText = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    PlaceholderKey = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicQuestions", x => x.Id);
                    table.UniqueConstraint("AK_ToeicQuestions_Id_Exam", x => new { x.Id, x.ExamVersionId });
                    table.CheckConstraint("CK_ToeicQuestions_Part", "[PartNumber] IN (5,6,7)");
                    table.CheckConstraint("CK_ToeicQuestions_PassageGroup", "[PartNumber] = 5 OR [PassageGroupId] IS NOT NULL");
                    table.CheckConstraint("CK_ToeicQuestions_Placeholder", "[PartNumber] <> 6 OR [PlaceholderKey] IS NOT NULL");
                    table.CheckConstraint("CK_ToeicQuestions_QuestionNumber", "[QuestionNumber] > 0");
                    table.CheckConstraint("CK_ToeicQuestions_Text", "[PartNumber] = 6 OR [QuestionText] IS NOT NULL");
                    table.ForeignKey(
                        name: "FK_ToeicQuestions_ToeicExamVersions_ExamVersionId",
                        column: x => x.ExamVersionId,
                        principalTable: "ToeicExamVersions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ToeicQuestions_ToeicPassageGroups_PassageGroupId_ExamVersionId",
                        columns: x => new { x.PassageGroupId, x.ExamVersionId },
                        principalTable: "ToeicPassageGroups",
                        principalColumns: new[] { "Id", "ExamVersionId" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ToeicAttemptQuestions",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AttemptId = table.Column<long>(type: "bigint", nullable: false),
                    ExamVersionId = table.Column<long>(type: "bigint", nullable: false),
                    QuestionId = table.Column<long>(type: "bigint", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicAttemptQuestions", x => x.Id);
                    table.UniqueConstraint("AK_ToeicAttemptQuestions_Attempt_Question", x => new { x.AttemptId, x.QuestionId });
                    table.CheckConstraint("CK_ToeicAttemptQuestions_Order", "[DisplayOrder] > 0");
                    table.ForeignKey(
                        name: "FK_ToeicAttemptQuestions_ToeicExamAttempts_AttemptId_ExamVersionId",
                        columns: x => new { x.AttemptId, x.ExamVersionId },
                        principalTable: "ToeicExamAttempts",
                        principalColumns: new[] { "Id", "ExamVersionId" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ToeicAttemptQuestions_ToeicQuestions_QuestionId_ExamVersionId",
                        columns: x => new { x.QuestionId, x.ExamVersionId },
                        principalTable: "ToeicQuestions",
                        principalColumns: new[] { "Id", "ExamVersionId" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ToeicQuestionOptions",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QuestionId = table.Column<long>(type: "bigint", nullable: false),
                    OptionCode = table.Column<string>(type: "nchar(1)", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ImagePath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicQuestionOptions", x => x.Id);
                    table.UniqueConstraint("AK_ToeicQuestionOptions_Id_Question", x => new { x.Id, x.QuestionId });
                    table.CheckConstraint("CK_ToeicQuestionOptions_Code", "[OptionCode] IN ('A','B','C','D')");
                    table.CheckConstraint("CK_ToeicQuestionOptions_Content", "[Content] IS NOT NULL OR [ImagePath] IS NOT NULL");
                    table.CheckConstraint("CK_ToeicQuestionOptions_Order", "[DisplayOrder] BETWEEN 1 AND 4");
                    table.ForeignKey(
                        name: "FK_ToeicQuestionOptions_ToeicQuestions_QuestionId",
                        column: x => x.QuestionId,
                        principalTable: "ToeicQuestions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ToeicAttemptOptions",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AttemptId = table.Column<long>(type: "bigint", nullable: false),
                    QuestionId = table.Column<long>(type: "bigint", nullable: false),
                    OptionId = table.Column<long>(type: "bigint", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    DisplayLabel = table.Column<string>(type: "nchar(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicAttemptOptions", x => x.Id);
                    table.UniqueConstraint("AK_ToeicAttemptOptions_Attempt_Question_Option", x => new { x.AttemptId, x.QuestionId, x.OptionId });
                    table.CheckConstraint("CK_ToeicAttemptOptions_Label", "[DisplayLabel] IN ('A','B','C','D')");
                    table.CheckConstraint("CK_ToeicAttemptOptions_Order", "[DisplayOrder] BETWEEN 1 AND 4");
                    table.ForeignKey(
                        name: "FK_ToeicAttemptOptions_ToeicAttemptQuestions_AttemptId_QuestionId",
                        columns: x => new { x.AttemptId, x.QuestionId },
                        principalTable: "ToeicAttemptQuestions",
                        principalColumns: new[] { "AttemptId", "QuestionId" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ToeicAttemptOptions_ToeicExamAttempts_AttemptId",
                        column: x => x.AttemptId,
                        principalTable: "ToeicExamAttempts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ToeicAttemptOptions_ToeicQuestionOptions_OptionId_QuestionId",
                        columns: x => new { x.OptionId, x.QuestionId },
                        principalTable: "ToeicQuestionOptions",
                        principalColumns: new[] { "Id", "QuestionId" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ToeicQuestionAnswerKeys",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QuestionId = table.Column<long>(type: "bigint", nullable: false),
                    CorrectOptionId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicQuestionAnswerKeys", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ToeicQuestionAnswerKeys_ToeicQuestionOptions_CorrectOptionId_QuestionId",
                        columns: x => new { x.CorrectOptionId, x.QuestionId },
                        principalTable: "ToeicQuestionOptions",
                        principalColumns: new[] { "Id", "QuestionId" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ToeicQuestionAnswerKeys_ToeicQuestions_QuestionId",
                        column: x => x.QuestionId,
                        principalTable: "ToeicQuestions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ToeicAttemptAnswers",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AttemptId = table.Column<long>(type: "bigint", nullable: false),
                    QuestionId = table.Column<long>(type: "bigint", nullable: false),
                    SelectedOptionId = table.Column<long>(type: "bigint", nullable: true),
                    AnsweredAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsCorrect = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToeicAttemptAnswers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ToeicAttemptAnswers_ToeicAttemptOptions_AttemptId_QuestionId_SelectedOptionId",
                        columns: x => new { x.AttemptId, x.QuestionId, x.SelectedOptionId },
                        principalTable: "ToeicAttemptOptions",
                        principalColumns: new[] { "AttemptId", "QuestionId", "OptionId" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ToeicAttemptAnswers_ToeicAttemptQuestions_AttemptId_QuestionId",
                        columns: x => new { x.AttemptId, x.QuestionId },
                        principalTable: "ToeicAttemptQuestions",
                        principalColumns: new[] { "AttemptId", "QuestionId" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ToeicAttemptAnswers_ToeicExamAttempts_AttemptId",
                        column: x => x.AttemptId,
                        principalTable: "ToeicExamAttempts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ToeicAttemptAnswers_ToeicQuestions_QuestionId",
                        column: x => x.QuestionId,
                        principalTable: "ToeicQuestions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "UX_StudentProfiles_StudentCode",
                table: "StudentProfiles",
                column: "StudentCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_StudentProfiles_UserId",
                table: "StudentProfiles",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ToeicAttemptAnswers_AttemptId_QuestionId_SelectedOptionId",
                table: "ToeicAttemptAnswers",
                columns: new[] { "AttemptId", "QuestionId", "SelectedOptionId" });

            migrationBuilder.CreateIndex(
                name: "IX_ToeicAttemptAnswers_Question_IsCorrect",
                table: "ToeicAttemptAnswers",
                columns: new[] { "QuestionId", "IsCorrect" });

            migrationBuilder.CreateIndex(
                name: "UX_ToeicAttemptAnswers_Attempt_Question",
                table: "ToeicAttemptAnswers",
                columns: new[] { "AttemptId", "QuestionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ToeicAttemptOptions_OptionId_QuestionId",
                table: "ToeicAttemptOptions",
                columns: new[] { "OptionId", "QuestionId" });

            migrationBuilder.CreateIndex(
                name: "UX_ToeicAttemptOptions_Attempt_Question_Label",
                table: "ToeicAttemptOptions",
                columns: new[] { "AttemptId", "QuestionId", "DisplayLabel" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_ToeicAttemptOptions_Attempt_Question_Order",
                table: "ToeicAttemptOptions",
                columns: new[] { "AttemptId", "QuestionId", "DisplayOrder" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ToeicAttemptQuestions_AttemptId_ExamVersionId",
                table: "ToeicAttemptQuestions",
                columns: new[] { "AttemptId", "ExamVersionId" });

            migrationBuilder.CreateIndex(
                name: "IX_ToeicAttemptQuestions_QuestionId_ExamVersionId",
                table: "ToeicAttemptQuestions",
                columns: new[] { "QuestionId", "ExamVersionId" });

            migrationBuilder.CreateIndex(
                name: "UX_ToeicAttemptQuestions_Attempt_Order",
                table: "ToeicAttemptQuestions",
                columns: new[] { "AttemptId", "DisplayOrder" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ToeicExamAttempts_ExamVersionId",
                table: "ToeicExamAttempts",
                column: "ExamVersionId");

            migrationBuilder.CreateIndex(
                name: "IX_ToeicExamAttempts_Session_Status",
                table: "ToeicExamAttempts",
                columns: new[] { "SessionId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_ToeicExamAttempts_SessionId_ExamVersionId",
                table: "ToeicExamAttempts",
                columns: new[] { "SessionId", "ExamVersionId" });

            migrationBuilder.CreateIndex(
                name: "IX_ToeicExamAttempts_Student_Session",
                table: "ToeicExamAttempts",
                columns: new[] { "StudentUserId", "SessionId" });

            migrationBuilder.CreateIndex(
                name: "UX_ToeicExamAttempts_Session_Student_No",
                table: "ToeicExamAttempts",
                columns: new[] { "SessionId", "StudentUserId", "AttemptNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ToeicExamImports_ImportedByUserId",
                table: "ToeicExamImports",
                column: "ImportedByUserId");

            migrationBuilder.CreateIndex(
                name: "UX_ToeicExamImports_Version_Hash",
                table: "ToeicExamImports",
                columns: new[] { "ExamVersionId", "FileHash" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ToeicExams_IsDeleted",
                table: "ToeicExams",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "UX_ToeicExams_ExamCode_Active",
                table: "ToeicExams",
                column: "ExamCode",
                unique: true,
                filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_ToeicExamSessions_ExamVersion",
                table: "ToeicExamSessions",
                column: "ExamVersionId");

            migrationBuilder.CreateIndex(
                name: "IX_ToeicExamSessions_Status_Time",
                table: "ToeicExamSessions",
                columns: new[] { "Status", "StartAt", "EndAt" });

            migrationBuilder.CreateIndex(
                name: "IX_ToeicExamVersions_Exam_Status",
                table: "ToeicExamVersions",
                columns: new[] { "ExamId", "Status" });

            migrationBuilder.CreateIndex(
                name: "UX_ToeicExamVersions_Exam_Version",
                table: "ToeicExamVersions",
                columns: new[] { "ExamId", "VersionNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_ToeicPassageDocuments_Group_Order",
                table: "ToeicPassageDocuments",
                columns: new[] { "PassageGroupId", "DisplayOrder" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_ToeicPassageGroups_Version_Part_Group",
                table: "ToeicPassageGroups",
                columns: new[] { "ExamVersionId", "PartNumber", "GroupNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ToeicQuestionAnswerKeys_CorrectOptionId_QuestionId",
                table: "ToeicQuestionAnswerKeys",
                columns: new[] { "CorrectOptionId", "QuestionId" });

            migrationBuilder.CreateIndex(
                name: "IX_ToeicQuestionAnswerKeys_QuestionId",
                table: "ToeicQuestionAnswerKeys",
                column: "QuestionId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_ToeicQuestionOptions_Question_Code",
                table: "ToeicQuestionOptions",
                columns: new[] { "QuestionId", "OptionCode" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_ToeicQuestionOptions_Question_Order",
                table: "ToeicQuestionOptions",
                columns: new[] { "QuestionId", "DisplayOrder" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ToeicQuestions_PassageGroup",
                table: "ToeicQuestions",
                column: "PassageGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_ToeicQuestions_PassageGroupId_ExamVersionId",
                table: "ToeicQuestions",
                columns: new[] { "PassageGroupId", "ExamVersionId" });

            migrationBuilder.CreateIndex(
                name: "IX_ToeicQuestions_Version_Part_Order",
                table: "ToeicQuestions",
                columns: new[] { "ExamVersionId", "PartNumber", "DisplayOrder" });

            migrationBuilder.CreateIndex(
                name: "UX_ToeicQuestions_Version_Number",
                table: "ToeicQuestions",
                columns: new[] { "ExamVersionId", "QuestionNumber" },
                unique: true);

            // Khóa bài làm: sau khi nộp (Status <> InProgress) không cho INSERT/UPDATE/DELETE đáp án
            migrationBuilder.Sql(@"
                CREATE OR ALTER TRIGGER dbo.TR_ToeicAttemptAnswers_LockSubmitted
                ON dbo.ToeicAttemptAnswers
                AFTER INSERT, UPDATE, DELETE
                AS
                BEGIN
                    SET NOCOUNT ON;
                    IF EXISTS (SELECT 1 FROM inserted i JOIN dbo.ToeicExamAttempts a ON a.Id = i.AttemptId WHERE a.Status <> N'InProgress')
                       OR EXISTS (SELECT 1 FROM deleted d JOIN dbo.ToeicExamAttempts a ON a.Id = d.AttemptId WHERE a.Status <> N'InProgress')
                    BEGIN
                        THROW 50001, N'Bài làm đã nộp, không được thay đổi đáp án.', 1;
                    END
                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP TRIGGER IF EXISTS dbo.TR_ToeicAttemptAnswers_LockSubmitted;");

            migrationBuilder.DropTable(
                name: "StudentProfiles");

            migrationBuilder.DropTable(
                name: "ToeicAttemptAnswers");

            migrationBuilder.DropTable(
                name: "ToeicExamImports");

            migrationBuilder.DropTable(
                name: "ToeicPassageDocuments");

            migrationBuilder.DropTable(
                name: "ToeicQuestionAnswerKeys");

            migrationBuilder.DropTable(
                name: "ToeicAttemptOptions");

            migrationBuilder.DropTable(
                name: "ToeicAttemptQuestions");

            migrationBuilder.DropTable(
                name: "ToeicQuestionOptions");

            migrationBuilder.DropTable(
                name: "ToeicExamAttempts");

            migrationBuilder.DropTable(
                name: "ToeicQuestions");

            migrationBuilder.DropTable(
                name: "ToeicExamSessions");

            migrationBuilder.DropTable(
                name: "ToeicPassageGroups");

            migrationBuilder.DropTable(
                name: "ToeicExamVersions");

            migrationBuilder.DropTable(
                name: "ToeicExams");
        }
    }
}
