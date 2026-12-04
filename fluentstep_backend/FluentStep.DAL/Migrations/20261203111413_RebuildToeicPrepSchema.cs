using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FluentStep.DAL.Migrations
{
    /// <inheritdoc />
    public partial class RebuildToeicPrepSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. Drop obsolete Payment & Progress tables + empty Test/Question/Answer tables
            migrationBuilder.DropTable(name: "CardPayments");
            migrationBuilder.DropTable(name: "Payments");
            migrationBuilder.DropTable(name: "Orders");
            migrationBuilder.DropTable(name: "UserProgresses");
            migrationBuilder.DropTable(name: "TestAnswers");
            migrationBuilder.DropTable(name: "TestResults");
            migrationBuilder.DropTable(name: "Answers");
            migrationBuilder.DropTable(name: "Questions");
            migrationBuilder.DropTable(name: "Tests");

            // 2. Drop old indexes & FKs on preserved tables (Users, Courses, Levels, Lessons, Sections)
            migrationBuilder.DropForeignKey(name: "FK_Levels_Courses_Course_Id", table: "Levels");
            migrationBuilder.DropForeignKey(name: "FK_Lessons_Levels_Level_Id", table: "Lessons");
            migrationBuilder.DropForeignKey(name: "FK_Sections_Lessons_Lesson_Id", table: "Sections");

            migrationBuilder.DropIndex(name: "IX_Levels_Course_Id", table: "Levels");
            migrationBuilder.DropIndex(name: "IX_Lessons_Level_Id", table: "Lessons");
            migrationBuilder.DropIndex(name: "IX_Sections_Lesson_Id", table: "Sections");

            // 3. Upgrade Users (preserve existing rows)
            migrationBuilder.RenameColumn(name: "Full_Name", table: "Users", newName: "FullName");
            migrationBuilder.RenameColumn(name: "Password_Hash", table: "Users", newName: "PasswordHash");
            migrationBuilder.RenameColumn(name: "Created_At", table: "Users", newName: "CreatedAt");

            migrationBuilder.AlterColumn<string>(
                name: "FullName",
                table: "Users",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Users",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "PasswordHash",
                table: "Users",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Role",
                table: "Users",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(name: "GoogleId", table: "Users", type: "nvarchar(128)", maxLength: 128, nullable: true);
            migrationBuilder.AddColumn<string>(name: "AuthProvider", table: "Users", type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "Local");
            migrationBuilder.AddColumn<string>(name: "AvatarUrl", table: "Users", type: "nvarchar(500)", maxLength: 500, nullable: true);
            migrationBuilder.AddColumn<int>(name: "TargetScore", table: "Users", type: "int", nullable: true);
            migrationBuilder.AddColumn<DateTime>(name: "UpdatedAt", table: "Users", type: "datetime2", nullable: true);
            migrationBuilder.AddColumn<bool>(name: "IsDeleted", table: "Users", type: "bit", nullable: false, defaultValue: false);
            migrationBuilder.AddColumn<DateTime>(name: "DeletedAt", table: "Users", type: "datetime2", nullable: true);

            // 4. Upgrade Courses (preserve existing rows)
            migrationBuilder.RenameColumn(name: "Thumbnail", table: "Courses", newName: "ThumbnailUrl");
            migrationBuilder.RenameColumn(name: "Created_At", table: "Courses", newName: "CreatedAt");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "Courses",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Courses",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "ThumbnailUrl",
                table: "Courses",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(name: "Slug", table: "Courses", type: "nvarchar(200)", maxLength: 200, nullable: false, defaultValue: "");
            migrationBuilder.AddColumn<int>(name: "ExamType", table: "Courses", type: "int", nullable: false, defaultValue: 1);
            migrationBuilder.AddColumn<bool>(name: "IsPublished", table: "Courses", type: "bit", nullable: false, defaultValue: true);
            migrationBuilder.AddColumn<DateTime>(name: "UpdatedAt", table: "Courses", type: "datetime2", nullable: true);
            migrationBuilder.AddColumn<bool>(name: "IsDeleted", table: "Courses", type: "bit", nullable: false, defaultValue: false);
            migrationBuilder.AddColumn<DateTime>(name: "DeletedAt", table: "Courses", type: "datetime2", nullable: true);

            migrationBuilder.Sql("UPDATE Courses SET Slug = 'toeic-lr-' + CAST(Id AS nvarchar(20)) WHERE Slug = '';");

            // 5. Upgrade Levels (preserve existing rows)
            migrationBuilder.DropColumn(name: "Price", table: "Levels");
            migrationBuilder.RenameColumn(name: "Course_Id", table: "Levels", newName: "CourseId");
            migrationBuilder.RenameColumn(name: "Sort_Order", table: "Levels", newName: "SortOrder");
            migrationBuilder.RenameColumn(name: "Is_Active", table: "Levels", newName: "IsActive");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "Levels",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Levels",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(name: "TargetScore", table: "Levels", type: "int", nullable: false, defaultValue: 300);
            migrationBuilder.AddColumn<DateTime>(name: "CreatedAt", table: "Levels", type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()");
            migrationBuilder.AddColumn<DateTime>(name: "UpdatedAt", table: "Levels", type: "datetime2", nullable: true);
            migrationBuilder.AddColumn<bool>(name: "IsDeleted", table: "Levels", type: "bit", nullable: false, defaultValue: false);
            migrationBuilder.AddColumn<DateTime>(name: "DeletedAt", table: "Levels", type: "datetime2", nullable: true);

            migrationBuilder.Sql("UPDATE Levels SET TargetScore = CASE Difficulty WHEN 1 THEN 300 WHEN 2 THEN 600 ELSE 800 END;");

            // 6. Upgrade Lessons (preserve existing rows)
            migrationBuilder.RenameColumn(name: "Level_Id", table: "Lessons", newName: "LevelId");
            migrationBuilder.RenameColumn(name: "Sort_Order", table: "Lessons", newName: "SortOrder");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "Lessons",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(name: "Description", table: "Lessons", type: "nvarchar(1000)", maxLength: 1000, nullable: true);
            migrationBuilder.AddColumn<int>(name: "DayNumber", table: "Lessons", type: "int", nullable: false, defaultValue: 1);
            migrationBuilder.AddColumn<int>(name: "Skill", table: "Lessons", type: "int", nullable: false, defaultValue: 1);
            migrationBuilder.AddColumn<int>(name: "EstimatedMinutes", table: "Lessons", type: "int", nullable: false, defaultValue: 30);
            migrationBuilder.AddColumn<bool>(name: "IsFreePreview", table: "Lessons", type: "bit", nullable: false, defaultValue: true);
            migrationBuilder.AddColumn<DateTime>(name: "CreatedAt", table: "Lessons", type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()");
            migrationBuilder.AddColumn<DateTime>(name: "UpdatedAt", table: "Lessons", type: "datetime2", nullable: true);
            migrationBuilder.AddColumn<bool>(name: "IsDeleted", table: "Lessons", type: "bit", nullable: false, defaultValue: false);
            migrationBuilder.AddColumn<DateTime>(name: "DeletedAt", table: "Lessons", type: "datetime2", nullable: true);

            migrationBuilder.Sql("UPDATE Lessons SET DayNumber = SortOrder;");

            // 7. Upgrade Sections (preserve existing rows)
            migrationBuilder.RenameColumn(name: "Lesson_Id", table: "Sections", newName: "LessonId");
            migrationBuilder.RenameColumn(name: "Video_Url", table: "Sections", newName: "VideoUrl");
            migrationBuilder.RenameColumn(name: "Theory_Content", table: "Sections", newName: "TheoryContent");
            migrationBuilder.RenameColumn(name: "Sort_Order", table: "Sections", newName: "SortOrder");
            migrationBuilder.RenameColumn(name: "Duration", table: "Sections", newName: "DurationSeconds");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "Sections",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "VideoUrl",
                table: "Sections",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "TheoryContent",
                table: "Sections",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(name: "SectionType", table: "Sections", type: "int", nullable: false, defaultValue: 1);
            migrationBuilder.AddColumn<int>(name: "PracticeTestId", table: "Sections", type: "int", nullable: true);
            migrationBuilder.AddColumn<DateTime>(name: "CreatedAt", table: "Sections", type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()");
            migrationBuilder.AddColumn<DateTime>(name: "UpdatedAt", table: "Sections", type: "datetime2", nullable: true);
            migrationBuilder.AddColumn<bool>(name: "IsDeleted", table: "Sections", type: "bit", nullable: false, defaultValue: false);
            migrationBuilder.AddColumn<DateTime>(name: "DeletedAt", table: "Sections", type: "datetime2", nullable: true);

            // 8. Upgrade UserLevels
            migrationBuilder.RenameColumn(name: "EnrolledAt", table: "UserLevels", newName: "UnlockedAt");
            migrationBuilder.AddColumn<int>(name: "Status", table: "UserLevels", type: "int", nullable: false, defaultValue: 1);
            migrationBuilder.AddColumn<DateTime>(name: "CompletedAt", table: "UserLevels", type: "datetime2", nullable: true);

            // 9. Create new & rebuilt TOEIC Prep tables
            migrationBuilder.CreateTable(
                name: "LessonVocabularies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                    LessonId = table.Column<int>(type: "int", nullable: false),
                    Word = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Phonetic = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PartOfSpeech = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    MeaningVi = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    ExampleSentence = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    AudioUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LessonVocabularies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LessonVocabularies_Lessons_LessonId",
                        column: x => x.LessonId,
                        principalTable: "Lessons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Tests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                    CourseId = table.Column<int>(type: "int", nullable: true),
                    LevelId = table.Column<int>(type: "int", nullable: true),
                    LessonId = table.Column<int>(type: "int", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ExamType = table.Column<int>(type: "int", nullable: false),
                    TestType = table.Column<int>(type: "int", nullable: false),
                    TimeLimitMinutes = table.Column<int>(type: "int", nullable: false),
                    TotalQuestions = table.Column<int>(type: "int", nullable: false),
                    PassScore = table.Column<int>(type: "int", nullable: true),
                    IsPublished = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tests", x => x.Id);
                    table.ForeignKey(name: "FK_Tests_Courses_CourseId", column: x => x.CourseId, principalTable: "Courses", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(name: "FK_Tests_Levels_LevelId", column: x => x.LevelId, principalTable: "Levels", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(name: "FK_Tests_Lessons_LessonId", column: x => x.LessonId, principalTable: "Lessons", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "QuestionGroups",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                    TestId = table.Column<int>(type: "int", nullable: false),
                    PartNumber = table.Column<byte>(type: "tinyint", nullable: false),
                    Skill = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Directions = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    PassageContent = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AudioUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Transcript = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuestionGroups", x => x.Id);
                    table.ForeignKey(name: "FK_QuestionGroups_Tests_TestId", column: x => x.TestId, principalTable: "Tests", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Questions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                    QuestionGroupId = table.Column<int>(type: "int", nullable: false),
                    QuestionNumber = table.Column<int>(type: "int", nullable: false),
                    QuestionType = table.Column<int>(type: "int", nullable: false),
                    QuestionText = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    AudioUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Explanation = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Questions", x => x.Id);
                    table.ForeignKey(name: "FK_Questions_QuestionGroups_QuestionGroupId", column: x => x.QuestionGroupId, principalTable: "QuestionGroups", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Answers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                    QuestionId = table.Column<int>(type: "int", nullable: false),
                    OptionLabel = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    AnswerText = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsCorrect = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Answers", x => x.Id);
                    table.ForeignKey(name: "FK_Answers_Questions_QuestionId", column: x => x.QuestionId, principalTable: "Questions", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UserSectionProgresses",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false),
                    SectionId = table.Column<int>(type: "int", nullable: false),
                    IsCompleted = table.Column<bool>(type: "bit", nullable: false),
                    ProgressPercent = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    PlaybackPositionSeconds = table.Column<int>(type: "int", nullable: false),
                    LastAccessedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserSectionProgresses", x => new { x.UserId, x.SectionId });
                    table.ForeignKey(name: "FK_UserSectionProgresses_Users_UserId", column: x => x.UserId, principalTable: "Users", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(name: "FK_UserSectionProgresses_Sections_SectionId", column: x => x.SectionId, principalTable: "Sections", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TestResults",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    TestId = table.Column<int>(type: "int", nullable: false),
                    Mode = table.Column<int>(type: "int", nullable: false),
                    TotalQuestions = table.Column<int>(type: "int", nullable: false),
                    CorrectCount = table.Column<int>(type: "int", nullable: false),
                    ListeningCorrect = table.Column<int>(type: "int", nullable: false),
                    ReadingCorrect = table.Column<int>(type: "int", nullable: false),
                    ListeningScore = table.Column<int>(type: "int", nullable: false),
                    ReadingScore = table.Column<int>(type: "int", nullable: false),
                    TotalScore = table.Column<int>(type: "int", nullable: false),
                    DurationSeconds = table.Column<int>(type: "int", nullable: false),
                    IsPassed = table.Column<bool>(type: "bit", nullable: false),
                    StartedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SubmittedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestResults", x => x.Id);
                    table.ForeignKey(name: "FK_TestResults_Users_UserId", column: x => x.UserId, principalTable: "Users", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(name: "FK_TestResults_Tests_TestId", column: x => x.TestId, principalTable: "Tests", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TestAnswers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                    TestResultId = table.Column<int>(type: "int", nullable: false),
                    QuestionId = table.Column<int>(type: "int", nullable: false),
                    SelectedAnswerId = table.Column<int>(type: "int", nullable: true),
                    IsCorrect = table.Column<bool>(type: "bit", nullable: false),
                    IsFlagged = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TestAnswers", x => x.Id);
                    table.ForeignKey(name: "FK_TestAnswers_TestResults_TestResultId", column: x => x.TestResultId, principalTable: "TestResults", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(name: "FK_TestAnswers_Questions_QuestionId", column: x => x.QuestionId, principalTable: "Questions", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(name: "FK_TestAnswers_Answers_SelectedAnswerId", column: x => x.SelectedAnswerId, principalTable: "Answers", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
                });

            // 10. Recreate Foreign Keys on preserved tables
            migrationBuilder.AddForeignKey(name: "FK_Levels_Courses_CourseId", table: "Levels", column: "CourseId", principalTable: "Courses", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
            migrationBuilder.AddForeignKey(name: "FK_Lessons_Levels_LevelId", table: "Lessons", column: "LevelId", principalTable: "Levels", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
            migrationBuilder.AddForeignKey(name: "FK_Sections_Lessons_LessonId", table: "Sections", column: "LessonId", principalTable: "Lessons", principalColumn: "Id", onDelete: ReferentialAction.Restrict);
            migrationBuilder.AddForeignKey(name: "FK_Sections_Tests_PracticeTestId", table: "Sections", column: "PracticeTestId", principalTable: "Tests", principalColumn: "Id", onDelete: ReferentialAction.Restrict);

            // 11. Create all intentional SQL Indexes (Filtered, Composite, Covering INCLUDE)
            migrationBuilder.CreateIndex(name: "UX_Users_Email_Active", table: "Users", column: "Email", unique: true, filter: "[IsDeleted] = 0");
            migrationBuilder.CreateIndex(name: "UX_Users_GoogleId_NotNull", table: "Users", column: "GoogleId", unique: true, filter: "[GoogleId] IS NOT NULL AND [IsDeleted] = 0");

            migrationBuilder.CreateIndex(name: "UX_Courses_Slug_Active", table: "Courses", column: "Slug", unique: true, filter: "[IsDeleted] = 0");
            migrationBuilder.CreateIndex(name: "IX_Courses_ExamType_Published", table: "Courses", columns: new[] { "ExamType", "IsPublished" }, filter: "[IsDeleted] = 0");

            migrationBuilder.CreateIndex(name: "IX_Levels_CourseId_SortOrder", table: "Levels", columns: new[] { "CourseId", "SortOrder" }, filter: "[IsDeleted] = 0");
            migrationBuilder.CreateIndex(name: "IX_Lessons_LevelId_SortOrder", table: "Lessons", columns: new[] { "LevelId", "SortOrder" }, filter: "[IsDeleted] = 0");
            migrationBuilder.CreateIndex(name: "IX_Sections_LessonId_SortOrder", table: "Sections", columns: new[] { "LessonId", "SortOrder" }, filter: "[IsDeleted] = 0");
            migrationBuilder.CreateIndex(name: "IX_Sections_PracticeTestId", table: "Sections", column: "PracticeTestId");
            migrationBuilder.CreateIndex(name: "IX_LessonVocabularies_LessonId_SortOrder", table: "LessonVocabularies", columns: new[] { "LessonId", "SortOrder" });

            migrationBuilder.CreateIndex(name: "IX_Tests_CourseId", table: "Tests", column: "CourseId");
            migrationBuilder.CreateIndex(name: "IX_Tests_ExamType_TestType_Published", table: "Tests", columns: new[] { "ExamType", "TestType", "IsPublished" }, filter: "[IsDeleted] = 0");
            migrationBuilder.CreateIndex(name: "IX_Tests_LessonId", table: "Tests", column: "LessonId", filter: "[LessonId] IS NOT NULL AND [IsDeleted] = 0");
            migrationBuilder.CreateIndex(name: "IX_Tests_LevelId", table: "Tests", column: "LevelId", filter: "[LevelId] IS NOT NULL AND [IsDeleted] = 0");

            migrationBuilder.CreateIndex(name: "IX_QuestionGroups_TestId_Part_Sort", table: "QuestionGroups", columns: new[] { "TestId", "PartNumber", "SortOrder" });
            migrationBuilder.CreateIndex(name: "IX_Questions_GroupId_Number", table: "Questions", columns: new[] { "QuestionGroupId", "QuestionNumber" });
            migrationBuilder.CreateIndex(name: "IX_Answers_QuestionId", table: "Answers", column: "QuestionId")
                .Annotation("SqlServer:Include", new[] { "OptionLabel", "IsCorrect" });

            migrationBuilder.CreateIndex(name: "IX_UserSectionProgresses_SectionId", table: "UserSectionProgresses", column: "SectionId");
            migrationBuilder.CreateIndex(name: "IX_UserSectionProgresses_UserId_Completed", table: "UserSectionProgresses", columns: new[] { "UserId", "IsCompleted" })
                .Annotation("SqlServer:Include", new[] { "SectionId", "CompletedAt" });

            migrationBuilder.CreateIndex(name: "IX_TestResults_TestId", table: "TestResults", column: "TestId");
            migrationBuilder.CreateIndex(name: "IX_TestResults_UserId_SubmittedAt", table: "TestResults", columns: new[] { "UserId", "SubmittedAt" }, descending: new[] { false, true });
            migrationBuilder.CreateIndex(name: "IX_TestResults_UserId_TestId_SubmittedAt", table: "TestResults", columns: new[] { "UserId", "TestId", "SubmittedAt" }, descending: new[] { false, false, true });

            migrationBuilder.CreateIndex(name: "IX_TestAnswers_QuestionId", table: "TestAnswers", column: "QuestionId");
            migrationBuilder.CreateIndex(name: "IX_TestAnswers_SelectedAnswerId", table: "TestAnswers", column: "SelectedAnswerId");
            migrationBuilder.CreateIndex(name: "UX_TestAnswers_ResultId_QuestionId", table: "TestAnswers", columns: new[] { "TestResultId", "QuestionId" }, unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            throw new NotSupportedException("Downgrading RebuildToeicPrepSchema is not supported.");
        }
    }
}
