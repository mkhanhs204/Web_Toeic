-- =============================================================================
-- Database: FSA_DB06 (Web_Toeic / FluentStep)
-- Generated: 2026-12-01
-- Description: Full schema (16 tables, PKs, FKs, indexes) and seed data.
-- =============================================================================

IF DB_ID(N'FSA_DB06') IS NULL
BEGIN
    CREATE DATABASE [FSA_DB06];
END
GO

USE [FSA_DB06];
GO

-- -----------------------------------------------------------------------------
-- 1. TABLES & PRIMARY KEYS
-- -----------------------------------------------------------------------------

IF OBJECT_ID(N'[dbo].[__EFMigrationsHistory]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[__EFMigrationsHistory] (
    [MigrationId] nvarchar(150) NOT NULL,
    [ProductVersion] nvarchar(32) NOT NULL,
    CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END
GO

IF OBJECT_ID(N'[dbo].[Courses]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Courses] (
    [Id] int IDENTITY(1, 1) NOT NULL,
    [Title] nvarchar(MAX) NOT NULL,
    [Description] nvarchar(MAX) NOT NULL,
    [Thumbnail] nvarchar(MAX) NOT NULL,
    [Created_At] datetime2 NOT NULL,
    CONSTRAINT [PK_Courses] PRIMARY KEY ([Id])
    );
END
GO

IF OBJECT_ID(N'[dbo].[Levels]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Levels] (
    [Id] int IDENTITY(1, 1) NOT NULL,
    [Course_Id] int NOT NULL,
    [Title] nvarchar(MAX) NOT NULL,
    [Description] nvarchar(MAX) NOT NULL,
    [Difficulty] int NOT NULL,
    [Price] int NOT NULL,
    [Sort_Order] int NOT NULL,
    [Is_Active] bit NOT NULL,
    CONSTRAINT [PK_Levels] PRIMARY KEY ([Id])
    );
END
GO

IF OBJECT_ID(N'[dbo].[Payments]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Payments] (
    [Id] int IDENTITY(1, 1) NOT NULL,
    [UserId] int NOT NULL,
    [LevelId] int NOT NULL,
    [Amount] bigint NOT NULL,
    [TransactionNo] nvarchar(MAX) NOT NULL,
    [BankCode] nvarchar(MAX) NOT NULL,
    [Status] nvarchar(MAX) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    CONSTRAINT [PK_Payments] PRIMARY KEY ([Id])
    );
END
GO

IF OBJECT_ID(N'[dbo].[Users]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Users] (
    [Id] int IDENTITY(1, 1) NOT NULL,
    [Full_Name] nvarchar(MAX) NOT NULL,
    [Email] nvarchar(MAX) NOT NULL,
    [Password_Hash] nvarchar(MAX) NOT NULL,
    [Role] nvarchar(MAX) NOT NULL,
    [Created_At] datetime2 NOT NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY ([Id])
    );
END
GO

IF OBJECT_ID(N'[dbo].[Lessons]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Lessons] (
    [Id] int IDENTITY(1, 1) NOT NULL,
    [Level_Id] int NOT NULL,
    [Title] nvarchar(MAX) NOT NULL,
    [Sort_Order] int NOT NULL,
    CONSTRAINT [PK_Lessons] PRIMARY KEY ([Id])
    );
END
GO

IF OBJECT_ID(N'[dbo].[Orders]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Orders] (
    [Id] int IDENTITY(1, 1) NOT NULL,
    [UserId] int NOT NULL,
    [LevelId] int NOT NULL,
    [Amount] decimal(18, 2) NOT NULL,
    [OrderCode] nvarchar(MAX) NOT NULL,
    [Status] nvarchar(MAX) NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Orders] PRIMARY KEY ([Id])
    );
END
GO

IF OBJECT_ID(N'[dbo].[Sections]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Sections] (
    [Id] int IDENTITY(1, 1) NOT NULL,
    [Lesson_Id] int NOT NULL,
    [Title] nvarchar(MAX) NOT NULL,
    [Video_Url] nvarchar(MAX) NOT NULL,
    [Theory_Content] nvarchar(MAX) NOT NULL,
    [Sort_Order] int NOT NULL,
    [Duration] int NOT NULL,
    CONSTRAINT [PK_Sections] PRIMARY KEY ([Id])
    );
END
GO

IF OBJECT_ID(N'[dbo].[Tests]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Tests] (
    [Id] int IDENTITY(1, 1) NOT NULL,
    [Lesson_Id] int NULL,
    [Level_Id] int NULL,
    [Title] nvarchar(MAX) NOT NULL,
    [Description] nvarchar(MAX) NULL,
    [TimeLimit] int NOT NULL,
    [IsActive] bit NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [LessonId] int NULL,
    [LevelId] int NULL,
    CONSTRAINT [PK_Tests] PRIMARY KEY ([Id])
    );
END
GO

IF OBJECT_ID(N'[dbo].[UserLevels]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[UserLevels] (
    [UserId] int NOT NULL,
    [LevelId] int NOT NULL,
    [EnrolledAt] datetime2 NOT NULL,
    CONSTRAINT [PK_UserLevels] PRIMARY KEY ([UserId], [LevelId])
    );
END
GO

IF OBJECT_ID(N'[dbo].[UserProgresses]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[UserProgresses] (
    [User_Id] int NOT NULL,
    [Section_Id] int NOT NULL,
    [Id] int NOT NULL,
    [Course_Id] int NOT NULL,
    [Level_Id] int NULL,
    [Lesson_Id] int NOT NULL,
    [Is_Completed] bit NOT NULL,
    [Progress_Percent] float NULL,
    [Playback_Position] time NULL,
    [Started_At] datetime2 NOT NULL,
    [Last_Updated] datetime2 NOT NULL,
    [Completed_At] datetime2 NULL,
    CONSTRAINT [PK_UserProgresses] PRIMARY KEY ([User_Id], [Section_Id])
    );
END
GO

IF OBJECT_ID(N'[dbo].[CardPayments]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[CardPayments] (
    [Id] int IDENTITY(1, 1) NOT NULL,
    [CardNumber] nvarchar(MAX) NOT NULL,
    [CardHolder] nvarchar(MAX) NOT NULL,
    [Expire] nvarchar(MAX) NOT NULL,
    [CVV] nvarchar(MAX) NOT NULL,
    [OTP] nvarchar(MAX) NOT NULL,
    [Amount] decimal(18, 2) NOT NULL,
    [OrderId] int NULL,
    CONSTRAINT [PK_CardPayments] PRIMARY KEY ([Id])
    );
END
GO

IF OBJECT_ID(N'[dbo].[Questions]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Questions] (
    [Id] int IDENTITY(1, 1) NOT NULL,
    [Test_Id] int NOT NULL,
    [Question_Text] nvarchar(MAX) NOT NULL,
    CONSTRAINT [PK_Questions] PRIMARY KEY ([Id])
    );
END
GO

IF OBJECT_ID(N'[dbo].[TestResults]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TestResults] (
    [Id] int IDENTITY(1, 1) NOT NULL,
    [User_Id] int NOT NULL,
    [Test_Id] int NOT NULL,
    [Score] real NOT NULL,
    [Submitted_At] datetime2 NOT NULL,
    CONSTRAINT [PK_TestResults] PRIMARY KEY ([Id])
    );
END
GO

IF OBJECT_ID(N'[dbo].[Answers]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Answers] (
    [Id] int IDENTITY(1, 1) NOT NULL,
    [Question_Id] int NOT NULL,
    [Answer_Text] nvarchar(MAX) NOT NULL,
    [Is_Correct] bit NOT NULL,
    CONSTRAINT [PK_Answers] PRIMARY KEY ([Id])
    );
END
GO

IF OBJECT_ID(N'[dbo].[TestAnswers]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TestAnswers] (
    [Id] int IDENTITY(1, 1) NOT NULL,
    [Result_Id] int NOT NULL,
    [Question_Id] int NOT NULL,
    [Answer_Id] int NOT NULL,
    CONSTRAINT [PK_TestAnswers] PRIMARY KEY ([Id])
    );
END
GO

-- -----------------------------------------------------------------------------
-- 2. FOREIGN KEYS
-- -----------------------------------------------------------------------------

IF OBJECT_ID(N'[dbo].[FK_Answers_Questions_Question_Id]', N'F') IS NULL
BEGIN
    ALTER TABLE [dbo].[Answers] ADD CONSTRAINT [FK_Answers_Questions_Question_Id] FOREIGN KEY ([Question_Id]) REFERENCES [dbo].[Questions] ([Id]);
END
GO

IF OBJECT_ID(N'[dbo].[FK_CardPayments_Orders_OrderId]', N'F') IS NULL
BEGIN
    ALTER TABLE [dbo].[CardPayments] ADD CONSTRAINT [FK_CardPayments_Orders_OrderId] FOREIGN KEY ([OrderId]) REFERENCES [dbo].[Orders] ([Id]);
END
GO

IF OBJECT_ID(N'[dbo].[FK_Lessons_Levels_Level_Id]', N'F') IS NULL
BEGIN
    ALTER TABLE [dbo].[Lessons] ADD CONSTRAINT [FK_Lessons_Levels_Level_Id] FOREIGN KEY ([Level_Id]) REFERENCES [dbo].[Levels] ([Id]);
END
GO

IF OBJECT_ID(N'[dbo].[FK_Levels_Courses_Course_Id]', N'F') IS NULL
BEGIN
    ALTER TABLE [dbo].[Levels] ADD CONSTRAINT [FK_Levels_Courses_Course_Id] FOREIGN KEY ([Course_Id]) REFERENCES [dbo].[Courses] ([Id]);
END
GO

IF OBJECT_ID(N'[dbo].[FK_Orders_Levels_LevelId]', N'F') IS NULL
BEGIN
    ALTER TABLE [dbo].[Orders] ADD CONSTRAINT [FK_Orders_Levels_LevelId] FOREIGN KEY ([LevelId]) REFERENCES [dbo].[Levels] ([Id]) ON DELETE CASCADE;
END
GO

IF OBJECT_ID(N'[dbo].[FK_Orders_Users_UserId]', N'F') IS NULL
BEGIN
    ALTER TABLE [dbo].[Orders] ADD CONSTRAINT [FK_Orders_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([Id]) ON DELETE CASCADE;
END
GO

IF OBJECT_ID(N'[dbo].[FK_Questions_Tests_Test_Id]', N'F') IS NULL
BEGIN
    ALTER TABLE [dbo].[Questions] ADD CONSTRAINT [FK_Questions_Tests_Test_Id] FOREIGN KEY ([Test_Id]) REFERENCES [dbo].[Tests] ([Id]);
END
GO

IF OBJECT_ID(N'[dbo].[FK_Sections_Lessons_Lesson_Id]', N'F') IS NULL
BEGIN
    ALTER TABLE [dbo].[Sections] ADD CONSTRAINT [FK_Sections_Lessons_Lesson_Id] FOREIGN KEY ([Lesson_Id]) REFERENCES [dbo].[Lessons] ([Id]);
END
GO

IF OBJECT_ID(N'[dbo].[FK_TestAnswers_Answers_Answer_Id]', N'F') IS NULL
BEGIN
    ALTER TABLE [dbo].[TestAnswers] ADD CONSTRAINT [FK_TestAnswers_Answers_Answer_Id] FOREIGN KEY ([Answer_Id]) REFERENCES [dbo].[Answers] ([Id]);
END
GO

IF OBJECT_ID(N'[dbo].[FK_TestAnswers_Questions_Question_Id]', N'F') IS NULL
BEGIN
    ALTER TABLE [dbo].[TestAnswers] ADD CONSTRAINT [FK_TestAnswers_Questions_Question_Id] FOREIGN KEY ([Question_Id]) REFERENCES [dbo].[Questions] ([Id]);
END
GO

IF OBJECT_ID(N'[dbo].[FK_TestAnswers_TestResults_Result_Id]', N'F') IS NULL
BEGIN
    ALTER TABLE [dbo].[TestAnswers] ADD CONSTRAINT [FK_TestAnswers_TestResults_Result_Id] FOREIGN KEY ([Result_Id]) REFERENCES [dbo].[TestResults] ([Id]);
END
GO

IF OBJECT_ID(N'[dbo].[FK_TestResults_Tests_Test_Id]', N'F') IS NULL
BEGIN
    ALTER TABLE [dbo].[TestResults] ADD CONSTRAINT [FK_TestResults_Tests_Test_Id] FOREIGN KEY ([Test_Id]) REFERENCES [dbo].[Tests] ([Id]);
END
GO

IF OBJECT_ID(N'[dbo].[FK_TestResults_Users_User_Id]', N'F') IS NULL
BEGIN
    ALTER TABLE [dbo].[TestResults] ADD CONSTRAINT [FK_TestResults_Users_User_Id] FOREIGN KEY ([User_Id]) REFERENCES [dbo].[Users] ([Id]);
END
GO

IF OBJECT_ID(N'[dbo].[FK_Tests_Lessons_LessonId]', N'F') IS NULL
BEGIN
    ALTER TABLE [dbo].[Tests] ADD CONSTRAINT [FK_Tests_Lessons_LessonId] FOREIGN KEY ([LessonId]) REFERENCES [dbo].[Lessons] ([Id]);
END
GO

IF OBJECT_ID(N'[dbo].[FK_Tests_Levels_LevelId]', N'F') IS NULL
BEGIN
    ALTER TABLE [dbo].[Tests] ADD CONSTRAINT [FK_Tests_Levels_LevelId] FOREIGN KEY ([LevelId]) REFERENCES [dbo].[Levels] ([Id]);
END
GO

IF OBJECT_ID(N'[dbo].[FK_UserLevels_Levels_LevelId]', N'F') IS NULL
BEGIN
    ALTER TABLE [dbo].[UserLevels] ADD CONSTRAINT [FK_UserLevels_Levels_LevelId] FOREIGN KEY ([LevelId]) REFERENCES [dbo].[Levels] ([Id]);
END
GO

IF OBJECT_ID(N'[dbo].[FK_UserLevels_Users_UserId]', N'F') IS NULL
BEGIN
    ALTER TABLE [dbo].[UserLevels] ADD CONSTRAINT [FK_UserLevels_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([Id]);
END
GO

IF OBJECT_ID(N'[dbo].[FK_UserProgresses_Courses_Course_Id]', N'F') IS NULL
BEGIN
    ALTER TABLE [dbo].[UserProgresses] ADD CONSTRAINT [FK_UserProgresses_Courses_Course_Id] FOREIGN KEY ([Course_Id]) REFERENCES [dbo].[Courses] ([Id]);
END
GO

IF OBJECT_ID(N'[dbo].[FK_UserProgresses_Lessons_Lesson_Id]', N'F') IS NULL
BEGIN
    ALTER TABLE [dbo].[UserProgresses] ADD CONSTRAINT [FK_UserProgresses_Lessons_Lesson_Id] FOREIGN KEY ([Lesson_Id]) REFERENCES [dbo].[Lessons] ([Id]);
END
GO

IF OBJECT_ID(N'[dbo].[FK_UserProgresses_Levels_Level_Id]', N'F') IS NULL
BEGIN
    ALTER TABLE [dbo].[UserProgresses] ADD CONSTRAINT [FK_UserProgresses_Levels_Level_Id] FOREIGN KEY ([Level_Id]) REFERENCES [dbo].[Levels] ([Id]);
END
GO

IF OBJECT_ID(N'[dbo].[FK_UserProgresses_Sections_Section_Id]', N'F') IS NULL
BEGIN
    ALTER TABLE [dbo].[UserProgresses] ADD CONSTRAINT [FK_UserProgresses_Sections_Section_Id] FOREIGN KEY ([Section_Id]) REFERENCES [dbo].[Sections] ([Id]);
END
GO

IF OBJECT_ID(N'[dbo].[FK_UserProgresses_Users_User_Id]', N'F') IS NULL
BEGIN
    ALTER TABLE [dbo].[UserProgresses] ADD CONSTRAINT [FK_UserProgresses_Users_User_Id] FOREIGN KEY ([User_Id]) REFERENCES [dbo].[Users] ([Id]);
END
GO

-- -----------------------------------------------------------------------------
-- 3. INDEXES
-- -----------------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Answers_Question_Id' AND object_id = OBJECT_ID(N'[dbo].[Answers]'))
BEGIN
    CREATE INDEX [IX_Answers_Question_Id] ON [dbo].[Answers] ([Question_Id]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_CardPayments_OrderId' AND object_id = OBJECT_ID(N'[dbo].[CardPayments]'))
BEGIN
    CREATE INDEX [IX_CardPayments_OrderId] ON [dbo].[CardPayments] ([OrderId]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Lessons_Level_Id' AND object_id = OBJECT_ID(N'[dbo].[Lessons]'))
BEGIN
    CREATE INDEX [IX_Lessons_Level_Id] ON [dbo].[Lessons] ([Level_Id]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Levels_Course_Id' AND object_id = OBJECT_ID(N'[dbo].[Levels]'))
BEGIN
    CREATE INDEX [IX_Levels_Course_Id] ON [dbo].[Levels] ([Course_Id]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Orders_LevelId' AND object_id = OBJECT_ID(N'[dbo].[Orders]'))
BEGIN
    CREATE INDEX [IX_Orders_LevelId] ON [dbo].[Orders] ([LevelId]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Orders_UserId' AND object_id = OBJECT_ID(N'[dbo].[Orders]'))
BEGIN
    CREATE INDEX [IX_Orders_UserId] ON [dbo].[Orders] ([UserId]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Questions_Test_Id' AND object_id = OBJECT_ID(N'[dbo].[Questions]'))
BEGIN
    CREATE INDEX [IX_Questions_Test_Id] ON [dbo].[Questions] ([Test_Id]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Sections_Lesson_Id' AND object_id = OBJECT_ID(N'[dbo].[Sections]'))
BEGIN
    CREATE INDEX [IX_Sections_Lesson_Id] ON [dbo].[Sections] ([Lesson_Id]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_TestAnswers_Answer_Id' AND object_id = OBJECT_ID(N'[dbo].[TestAnswers]'))
BEGIN
    CREATE INDEX [IX_TestAnswers_Answer_Id] ON [dbo].[TestAnswers] ([Answer_Id]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_TestAnswers_Question_Id' AND object_id = OBJECT_ID(N'[dbo].[TestAnswers]'))
BEGIN
    CREATE INDEX [IX_TestAnswers_Question_Id] ON [dbo].[TestAnswers] ([Question_Id]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_TestAnswers_Result_Id' AND object_id = OBJECT_ID(N'[dbo].[TestAnswers]'))
BEGIN
    CREATE INDEX [IX_TestAnswers_Result_Id] ON [dbo].[TestAnswers] ([Result_Id]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_TestResults_Test_Id' AND object_id = OBJECT_ID(N'[dbo].[TestResults]'))
BEGIN
    CREATE INDEX [IX_TestResults_Test_Id] ON [dbo].[TestResults] ([Test_Id]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_TestResults_User_Id' AND object_id = OBJECT_ID(N'[dbo].[TestResults]'))
BEGIN
    CREATE INDEX [IX_TestResults_User_Id] ON [dbo].[TestResults] ([User_Id]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Tests_LessonId' AND object_id = OBJECT_ID(N'[dbo].[Tests]'))
BEGIN
    CREATE INDEX [IX_Tests_LessonId] ON [dbo].[Tests] ([LessonId]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Tests_LevelId' AND object_id = OBJECT_ID(N'[dbo].[Tests]'))
BEGIN
    CREATE INDEX [IX_Tests_LevelId] ON [dbo].[Tests] ([LevelId]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_UserLevels_LevelId' AND object_id = OBJECT_ID(N'[dbo].[UserLevels]'))
BEGIN
    CREATE INDEX [IX_UserLevels_LevelId] ON [dbo].[UserLevels] ([LevelId]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_UserProgresses_Course_Id' AND object_id = OBJECT_ID(N'[dbo].[UserProgresses]'))
BEGIN
    CREATE INDEX [IX_UserProgresses_Course_Id] ON [dbo].[UserProgresses] ([Course_Id]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_UserProgresses_Lesson_Id' AND object_id = OBJECT_ID(N'[dbo].[UserProgresses]'))
BEGIN
    CREATE INDEX [IX_UserProgresses_Lesson_Id] ON [dbo].[UserProgresses] ([Lesson_Id]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_UserProgresses_Level_Id' AND object_id = OBJECT_ID(N'[dbo].[UserProgresses]'))
BEGIN
    CREATE INDEX [IX_UserProgresses_Level_Id] ON [dbo].[UserProgresses] ([Level_Id]);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_UserProgresses_Section_Id' AND object_id = OBJECT_ID(N'[dbo].[UserProgresses]'))
BEGIN
    CREATE INDEX [IX_UserProgresses_Section_Id] ON [dbo].[UserProgresses] ([Section_Id]);
END
GO

-- -----------------------------------------------------------------------------
-- 4. SEED DATA
-- -----------------------------------------------------------------------------

-- Seed data for [dbo].[__EFMigrationsHistory] (1 rows)
IF NOT EXISTS (SELECT 1 FROM [dbo].[__EFMigrationsHistory])
BEGIN
    INSERT INTO [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20251205085746_IniticialCreate', N'8.0.21');
END
GO

-- Seed data for [dbo].[Courses] (1 rows)
IF NOT EXISTS (SELECT 1 FROM [dbo].[Courses])
BEGIN
    SET IDENTITY_INSERT [dbo].[Courses] ON;
    INSERT INTO [dbo].[Courses] ([Id], [Title], [Description], [Thumbnail], [Created_At]) VALUES (1, N'Khóa học Toeic', N'Khóa học rèn luyện, hướng dẫn ôn tập và luyện thi Toeic', N'toeic.png', '2026-12-01T07:53:39.8136162');
    SET IDENTITY_INSERT [dbo].[Courses] OFF;
END
GO

-- Seed data for [dbo].[Levels] (3 rows)
IF NOT EXISTS (SELECT 1 FROM [dbo].[Levels])
BEGIN
    SET IDENTITY_INSERT [dbo].[Levels] ON;
    INSERT INTO [dbo].[Levels] ([Id], [Course_Id], [Title], [Description], [Difficulty], [Price], [Sort_Order], [Is_Active]) VALUES (1, 1, N'Level 1: Nền tảng Toeic 0 - 300+', N'Học các kiến thức nền tảng ngữ pháp và từ vựng cơ bản', 1, 100, 1, 1);
    INSERT INTO [dbo].[Levels] ([Id], [Course_Id], [Title], [Description], [Difficulty], [Price], [Sort_Order], [Is_Active]) VALUES (2, 1, N'Level 2: Trung cấp Toeic 300 - 600+ ', N'Khoá học về từ vựng Trung Cấp và Toeic 600+', 2, 200, 2, 1);
    INSERT INTO [dbo].[Levels] ([Id], [Course_Id], [Title], [Description], [Difficulty], [Price], [Sort_Order], [Is_Active]) VALUES (3, 1, N'Level 3: Chuyên Sâu Toeic 800+', N'Khoá học về từ vựng Chuyên Sâu và Toeic 800+', 3, 300, 3, 1);
    SET IDENTITY_INSERT [dbo].[Levels] OFF;
END
GO

-- Seed data for [dbo].[Users] (4 rows)
IF NOT EXISTS (SELECT 1 FROM [dbo].[Users])
BEGIN
    SET IDENTITY_INSERT [dbo].[Users] ON;
    INSERT INTO [dbo].[Users] ([Id], [Full_Name], [Email], [Password_Hash], [Role], [Created_At]) VALUES (1, N'Admin User', N'admin@example.com', N'$2a$11$FAmxRYLo95Vg4zGkdMPz9.jrzJRwcoGV2a1vtMxvdVD14IlnFGE0.', N'admin', '2026-12-01T07:53:38.7158574');
    INSERT INTO [dbo].[Users] ([Id], [Full_Name], [Email], [Password_Hash], [Role], [Created_At]) VALUES (2, N'Student One', N'student1@example.com', N'$2a$11$fvQjCHFgnRfkSaxdNVqHrOolewCAGzuZptQ8Bm1GijV.fzgbfOQyC', N'student', '2026-12-01T07:53:39.1253469');
    INSERT INTO [dbo].[Users] ([Id], [Full_Name], [Email], [Password_Hash], [Role], [Created_At]) VALUES (3, N'Student Two', N'student2@example.com', N'$2a$11$ceoBbXBknpze2VlaCMixfO16eR.9l9QtDMpA/3HMEYJ.uh8Wg4F3u', N'student', '2026-12-01T07:53:39.4509609');
    INSERT INTO [dbo].[Users] ([Id], [Full_Name], [Email], [Password_Hash], [Role], [Created_At]) VALUES (4, N'Student Three', N'student3@example.com', N'$2a$11$K5F65r5967TJu15reKBMb.0VtS2mOuUIBmFQjQDNbI0eKrr5DtS22', N'student', '2026-12-01T07:53:39.5597450');
    SET IDENTITY_INSERT [dbo].[Users] OFF;
END
GO

-- Seed data for [dbo].[Lessons] (15 rows)
IF NOT EXISTS (SELECT 1 FROM [dbo].[Lessons])
BEGIN
    SET IDENTITY_INSERT [dbo].[Lessons] ON;
    INSERT INTO [dbo].[Lessons] ([Id], [Level_Id], [Title], [Sort_Order]) VALUES (1, 1, N'Lesson 1: INTRODUCTION', 1);
    INSERT INTO [dbo].[Lessons] ([Id], [Level_Id], [Title], [Sort_Order]) VALUES (2, 1, N'Lesson 2: Danh từ', 2);
    INSERT INTO [dbo].[Lessons] ([Id], [Level_Id], [Title], [Sort_Order]) VALUES (3, 1, N'Lesson 3: Động từ', 3);
    INSERT INTO [dbo].[Lessons] ([Id], [Level_Id], [Title], [Sort_Order]) VALUES (4, 1, N'Lesson 4: Đại từ', 4);
    INSERT INTO [dbo].[Lessons] ([Id], [Level_Id], [Title], [Sort_Order]) VALUES (5, 1, N'Lesson 5: Tính từ và trạng từ', 5);
    INSERT INTO [dbo].[Lessons] ([Id], [Level_Id], [Title], [Sort_Order]) VALUES (6, 1, N'Lesson 6: Giới từ', 6);
    INSERT INTO [dbo].[Lessons] ([Id], [Level_Id], [Title], [Sort_Order]) VALUES (7, 1, N'Lesson 7: Các mẫu câu', 7);
    INSERT INTO [dbo].[Lessons] ([Id], [Level_Id], [Title], [Sort_Order]) VALUES (8, 2, N'Bài 5: Angular Framework', 1);
    INSERT INTO [dbo].[Lessons] ([Id], [Level_Id], [Title], [Sort_Order]) VALUES (9, 2, N'Bài 6: RESTful API', 2);
    INSERT INTO [dbo].[Lessons] ([Id], [Level_Id], [Title], [Sort_Order]) VALUES (10, 2, N'Bài 7: Database và SQL', 3);
    INSERT INTO [dbo].[Lessons] ([Id], [Level_Id], [Title], [Sort_Order]) VALUES (11, 2, N'Bài 8: Authentication & Authorization', 4);
    INSERT INTO [dbo].[Lessons] ([Id], [Level_Id], [Title], [Sort_Order]) VALUES (12, 3, N'Bài 9: Advanced Angular Patterns', 1);
    INSERT INTO [dbo].[Lessons] ([Id], [Level_Id], [Title], [Sort_Order]) VALUES (13, 3, N'Bài 10: Performance Optimization', 2);
    INSERT INTO [dbo].[Lessons] ([Id], [Level_Id], [Title], [Sort_Order]) VALUES (14, 3, N'Bài 11: Deployment và CI/CD', 3);
    INSERT INTO [dbo].[Lessons] ([Id], [Level_Id], [Title], [Sort_Order]) VALUES (15, 3, N'Bài 12: Security Best Practices', 4);
    SET IDENTITY_INSERT [dbo].[Lessons] OFF;
END
GO

-- Seed data for [dbo].[Sections] (23 rows)
IF NOT EXISTS (SELECT 1 FROM [dbo].[Sections])
BEGIN
    SET IDENTITY_INSERT [dbo].[Sections] ON;
    INSERT INTO [dbo].[Sections] ([Id], [Lesson_Id], [Title], [Video_Url], [Theory_Content], [Sort_Order], [Duration]) VALUES (1, 1, N'1.1 Giới thiệu khóa học', N'https://res.cloudinary.com/diuljhc03/video/upload/v1764686592/L1S1_final.mp4_c6cxrx.mp4', N'<h3>Chào mừng đến với khóa học!</h3><p>Trong bài học này, chúng ta sẽ tìm hiểu tổng quan về lập trình web, các công nghệ cần thiết và lộ trình học tập.</p><ul><li>Tổng quan về Web Development</li><li>Các công nghệ Frontend và Backend</li><li>Môi trường phát triển</li></ul>', 1, 600);
    INSERT INTO [dbo].[Sections] ([Id], [Lesson_Id], [Title], [Video_Url], [Theory_Content], [Sort_Order], [Duration]) VALUES (2, 1, N'1.2 Giới thiệu về cấu trúc cơ bản của câu trong Tiếng Anh', N'https://res.cloudinary.com/diuljhc03/video/upload/v1764686595/L1S2_final.mp4_jmlfy5.mp4', N'<h3>Coming soon</h3><p>Sắp ra mắt</p>', 2, 900);
    INSERT INTO [dbo].[Sections] ([Id], [Lesson_Id], [Title], [Video_Url], [Theory_Content], [Sort_Order], [Duration]) VALUES (3, 2, N'2.1 Các loại danh từ', N'https://res.cloudinary.com/diuljhc03/video/upload/v1764701095/1._C%C3%81C_LO%E1%BA%A0I_DANH_T%E1%BB%AA.mp4_emql9o.mp4', N'<h3>HTML là gì?</h3><p>HTML (HyperText Markup Language) là ngôn ngữ đánh dấu để tạo cấu trúc cho trang web. Học về các thẻ HTML cơ bản như &lt;html&gt;, &lt;head&gt;, &lt;body&gt;, &lt;div&gt;, &lt;p&gt;, &lt;h1&gt;-&lt;h6&gt;.</p>', 1, 900);
    INSERT INTO [dbo].[Sections] ([Id], [Lesson_Id], [Title], [Video_Url], [Theory_Content], [Sort_Order], [Duration]) VALUES (4, 2, N'2.2 Phân biệt danh từ đếm được và không đếm được', N'https://res.cloudinary.com/diuljhc03/video/upload/v1764686663/2.mp4_5_xwsk8x.mp4', N'<h3>Xử lý Form</h3><p>Học cách tạo form, các loại input, validation và submit form.</p>', 2, 1200);
    INSERT INTO [dbo].[Sections] ([Id], [Lesson_Id], [Title], [Video_Url], [Theory_Content], [Sort_Order], [Duration]) VALUES (5, 2, N'2.3 Danh từ sở hữu cách', N'https://res.cloudinary.com/diuljhc03/video/upload/v1764686676/3.mp4_2_zcschc.mp4', N'<h3>HTML có ý nghĩa</h3><p>Sử dụng các thẻ semantic như &lt;header&gt;, &lt;nav&gt;, &lt;main&gt;, &lt;section&gt;, &lt;article&gt;, &lt;footer&gt; để tạo cấu trúc rõ ràng.</p>', 3, 2000);
    INSERT INTO [dbo].[Sections] ([Id], [Lesson_Id], [Title], [Video_Url], [Theory_Content], [Sort_Order], [Duration]) VALUES (6, 2, N'2.4 Hạn định từ', N'https://res.cloudinary.com/diuljhc03/video/upload/v1764686717/4.mp4_ys34sv.mp4', N'<h3>HTML có ý nghĩa</h3><p>Sử dụng các thẻ semantic như &lt;header&gt;, &lt;nav&gt;, &lt;main&gt;, &lt;section&gt;, &lt;article&gt;, &lt;footer&gt; để tạo cấu trúc rõ ràng.</p>', 4, 2000);
    INSERT INTO [dbo].[Sections] ([Id], [Lesson_Id], [Title], [Video_Url], [Theory_Content], [Sort_Order], [Duration]) VALUES (7, 3, N'3.1 Các loại động từ', N'https://res.cloudinary.com/diuljhc03/video/upload/v1764700665/1.mp4_c1ouul.mp4', N'<h3>CSS cơ bản</h3><p>Học về CSS selectors, properties, values, và cách áp dụng style cho HTML elements.</p>', 1, 1100);
    INSERT INTO [dbo].[Sections] ([Id], [Lesson_Id], [Title], [Video_Url], [Theory_Content], [Sort_Order], [Duration]) VALUES (8, 3, N'3.2 Thì hiện tại đơn', N'https://res.cloudinary.com/diuljhc03/video/upload/v1764700660/2.mp4_5_bhwqeb.mp4', N'<h3>Flexbox Layout</h3><p>Học cách sử dụng Flexbox để tạo layout responsive và linh hoạt.</p>', 2, 1300);
    INSERT INTO [dbo].[Sections] ([Id], [Lesson_Id], [Title], [Video_Url], [Theory_Content], [Sort_Order], [Duration]) VALUES (9, 3, N'3.3 Thì hiện tại tiếp diễn', N'https://res.cloudinary.com/diuljhc03/video/upload/v1764700658/4.mp4_qdbunr.mp4', N'<h3>CSS Grid</h3><p>Học về CSS Grid để tạo layout phức tạp và chuyên nghiệp.</p>', 3, 1400);
    INSERT INTO [dbo].[Sections] ([Id], [Lesson_Id], [Title], [Video_Url], [Theory_Content], [Sort_Order], [Duration]) VALUES (10, 3, N'3.4 Thì quá khứ đơn', N'https://res.cloudinary.com/diuljhc03/video/upload/v1764700658/5.mp4_t1ctal.mp4', N'<h3>CSS Grid</h3><p>Học về CSS Grid để tạo layout phức tạp và chuyên nghiệp.</p>', 4, 1400);
    INSERT INTO [dbo].[Sections] ([Id], [Lesson_Id], [Title], [Video_Url], [Theory_Content], [Sort_Order], [Duration]) VALUES (11, 3, N'3.5 Thì tương lai đơn và tương lai gần', N'https://res.cloudinary.com/diuljhc03/video/upload/v1764700661/6.mp4_itehpg.mp4', N'<h3>CSS Grid</h3><p>Học về CSS Grid để tạo layout phức tạp và chuyên nghiệp.</p>', 5, 1400);
    INSERT INTO [dbo].[Sections] ([Id], [Lesson_Id], [Title], [Video_Url], [Theory_Content], [Sort_Order], [Duration]) VALUES (12, 3, N'3.6 Danh động từ và động từ nguyên thể', N'https://res.cloudinary.com/diuljhc03/video/upload/v1764700608/7.mp4_3_xbf7lm.mp4', N'<h3> Coming soon</h3>', 6, 2500);
    INSERT INTO [dbo].[Sections] ([Id], [Lesson_Id], [Title], [Video_Url], [Theory_Content], [Sort_Order], [Duration]) VALUES (13, 4, N'4.1 Tính từ sở hữu và đại từ sở hữu ', N'https://res.cloudinary.com/diuljhc03/video/upload/v1764700834/2.mp4_5_lqf4a2.mp4', N'<h3>Giới thiệu JavaScript</h3><p>Học về biến, kiểu dữ liệu, toán tử, và cấu trúc điều khiển trong JavaScript.</p>', 1, 1500);
    INSERT INTO [dbo].[Sections] ([Id], [Lesson_Id], [Title], [Video_Url], [Theory_Content], [Sort_Order], [Duration]) VALUES (14, 4, N'4.2 Đại từ phản thân', N'https://res.cloudinary.com/diuljhc03/video/upload/v1764700835/3.mp4_we0swz.mp4', N'<h3>Functions và Objects</h3><p>Học cách tạo và sử dụng functions, objects, arrays trong JavaScript.</p>', 2, 1600);
    INSERT INTO [dbo].[Sections] ([Id], [Lesson_Id], [Title], [Video_Url], [Theory_Content], [Sort_Order], [Duration]) VALUES (15, 5, N'5.1 Giới thiệu về Tính từ', N'https://res.cloudinary.com/diuljhc03/video/upload/v1764700887/1.mp4_zkyiq4.mp4', N'<h3>Angular Framework</h3><p>Tìm hiểu về Angular, kiến trúc, components, modules, và cách setup project Angular.</p>', 1, 1800);
    INSERT INTO [dbo].[Sections] ([Id], [Lesson_Id], [Title], [Video_Url], [Theory_Content], [Sort_Order], [Duration]) VALUES (16, 5, N'5.2 Các loại Tính từ và trật tự Tính từ', N'https://res.cloudinary.com/diuljhc03/video/upload/v1764700888/2.mp4_5_ckwwzz.mp4', N'<h3>Components</h3><p>Học cách tạo components, sử dụng templates, data binding, và directives.</p>', 2, 2000);
    INSERT INTO [dbo].[Sections] ([Id], [Lesson_Id], [Title], [Video_Url], [Theory_Content], [Sort_Order], [Duration]) VALUES (17, 5, N'5.3 Giới thiệu về Trạng Từ', N'https://res.cloudinary.com/diuljhc03/video/upload/v1764700884/3.mp4_2_wavx7u.mp4', N'<h3>Services</h3><p>Học về services, dependency injection, và cách tổ chức code trong Angular.</p>', 3, 1900);
    INSERT INTO [dbo].[Sections] ([Id], [Lesson_Id], [Title], [Video_Url], [Theory_Content], [Sort_Order], [Duration]) VALUES (18, 5, N'5.4 Vị trí Trạng từ và Luyện tập', N'https://res.cloudinary.com/diuljhc03/video/upload/v1764700886/4.mp4_irtmtm.mp4', N'<h3>Coming soon</h3>', 4, 2000);
    INSERT INTO [dbo].[Sections] ([Id], [Lesson_Id], [Title], [Video_Url], [Theory_Content], [Sort_Order], [Duration]) VALUES (19, 5, N'5.5 So sánh với tính từ và trạng từ', N'https://res.cloudinary.com/diuljhc03/video/upload/v1764700897/5.mp4_wwvwp7.mp4', N'<h3>Coming soon</h3>', 5, 2000);
    INSERT INTO [dbo].[Sections] ([Id], [Lesson_Id], [Title], [Video_Url], [Theory_Content], [Sort_Order], [Duration]) VALUES (20, 6, N'6.1 Giới từ chỉ thời gian', N'https://res.cloudinary.com/diuljhc03/video/upload/v1764700968/2.mp4_5_wvhblo.mp4', N'<h3>REST API là gì?</h3><p>Tìm hiểu về RESTful API, HTTP methods (GET, POST, PUT, DELETE), và cách thiết kế API.</p>', 1, 1500);
    INSERT INTO [dbo].[Sections] ([Id], [Lesson_Id], [Title], [Video_Url], [Theory_Content], [Sort_Order], [Duration]) VALUES (21, 7, N'7.1 Bổ Ngữ', N'https://res.cloudinary.com/diuljhc03/video/upload/v1764701124/1.mp4_cvn9ju.mp4', N'<h3>Database cơ bản</h3><p>Tìm hiểu về database, SQL Server, tables, relationships, và normalization.</p>', 1, 1600);
    INSERT INTO [dbo].[Sections] ([Id], [Lesson_Id], [Title], [Video_Url], [Theory_Content], [Sort_Order], [Duration]) VALUES (22, 7, N'7.2 Cấu trúc câu - Các loại câu trong tiếng anh', N'https://res.cloudinary.com/diuljhc03/video/upload/v1764701183/2.mp4_5_e1zrf1.mp4', N'<h3>ORM với EF Core</h3><p>Học cách sử dụng Entity Framework Core để làm việc với database trong .NET.</p>', 2, 2200);
    INSERT INTO [dbo].[Sections] ([Id], [Lesson_Id], [Title], [Video_Url], [Theory_Content], [Sort_Order], [Duration]) VALUES (23, 7, N'7.3 Cấu trúc câu - There và chủ ngữ giả IT', N'https://res.cloudinary.com/diuljhc03/video/upload/v1764701177/3.mp4_3_ivux9p.mp4', N'<h3>Database Migrations</h3><p>Học về migrations, cách tạo và cập nhật database schema, seeding data.</p>', 3, 1900);
    SET IDENTITY_INSERT [dbo].[Sections] OFF;
END
GO

