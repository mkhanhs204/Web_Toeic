-- =============================================================================
-- Database: FSA_DB06 (Web_Toeic / FluentStep - Milestone TOEIC Prep Schema)
-- Updated: 2026-12-03
-- Description: Clean 14-table schema, Soft Delete, 25 SQL Indexes & EF History.
-- Note: Seed data (Users, TOEIC 3-level course, Vocabularies, Sample Test) is
--       automatically populated idempotently by SendData on API startup.
-- =============================================================================

IF DB_ID(N'FSA_DB06') IS NULL
BEGIN
    CREATE DATABASE [FSA_DB06];
END
GO

USE [FSA_DB06];
GO

-- -----------------------------------------------------------------------------
-- 1. EF CORE MIGRATIONS HISTORY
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

IF NOT EXISTS (SELECT 1 FROM [dbo].[__EFMigrationsHistory] WHERE [MigrationId] = N'20251205085746_IniticialCreate')
    INSERT INTO [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251205085746_IniticialCreate', N'8.0.21');
GO

IF NOT EXISTS (SELECT 1 FROM [dbo].[__EFMigrationsHistory] WHERE [MigrationId] = N'20261203111413_RebuildToeicPrepSchema')
    INSERT INTO [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261203111413_RebuildToeicPrepSchema', N'8.0.21');
GO

-- -----------------------------------------------------------------------------
-- 2. TABLES & FOREIGN KEYS (14 TABLES)
-- -----------------------------------------------------------------------------

IF OBJECT_ID(N'[dbo].[Courses]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Courses] (
        [Id] int NOT NULL IDENTITY,
        [Title] nvarchar(200) NOT NULL,
        [Slug] nvarchar(200) NOT NULL,
        [Description] nvarchar(1000) NOT NULL,
        [ThumbnailUrl] nvarchar(500) NULL,
        [ExamType] int NOT NULL,
        [IsPublished] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAt] datetime2 NULL,
        CONSTRAINT [PK_Courses] PRIMARY KEY ([Id])
    );
END
GO

IF OBJECT_ID(N'[dbo].[Users]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Users] (
        [Id] int NOT NULL IDENTITY,
        [FullName] nvarchar(150) NOT NULL,
        [Email] nvarchar(256) NOT NULL,
        [PasswordHash] nvarchar(255) NULL,
        [GoogleId] nvarchar(128) NULL,
        [AuthProvider] nvarchar(20) NOT NULL,
        [AvatarUrl] nvarchar(500) NULL,
        [Role] nvarchar(20) NOT NULL,
        [TargetScore] int NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAt] datetime2 NULL,
        CONSTRAINT [PK_Users] PRIMARY KEY ([Id])
    );
END
GO

IF OBJECT_ID(N'[dbo].[Levels]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Levels] (
        [Id] int NOT NULL IDENTITY,
        [CourseId] int NOT NULL,
        [Title] nvarchar(200) NOT NULL,
        [Description] nvarchar(1000) NOT NULL,
        [Difficulty] int NOT NULL,
        [TargetScore] int NOT NULL,
        [SortOrder] int NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAt] datetime2 NULL,
        CONSTRAINT [PK_Levels] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Levels_Courses_CourseId] FOREIGN KEY ([CourseId]) REFERENCES [dbo].[Courses] ([Id]) ON DELETE NO ACTION
    );
END
GO

IF OBJECT_ID(N'[dbo].[Lessons]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Lessons] (
        [Id] int NOT NULL IDENTITY,
        [LevelId] int NOT NULL,
        [Title] nvarchar(200) NOT NULL,
        [Description] nvarchar(1000) NULL,
        [DayNumber] int NOT NULL,
        [Skill] int NOT NULL,
        [EstimatedMinutes] int NOT NULL,
        [SortOrder] int NOT NULL,
        [IsFreePreview] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAt] datetime2 NULL,
        CONSTRAINT [PK_Lessons] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Lessons_Levels_LevelId] FOREIGN KEY ([LevelId]) REFERENCES [dbo].[Levels] ([Id]) ON DELETE NO ACTION
    );
END
GO

IF OBJECT_ID(N'[dbo].[UserLevels]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[UserLevels] (
        [UserId] int NOT NULL,
        [LevelId] int NOT NULL,
        [Status] int NOT NULL,
        [UnlockedAt] datetime2 NOT NULL,
        [CompletedAt] datetime2 NULL,
        CONSTRAINT [PK_UserLevels] PRIMARY KEY ([UserId], [LevelId]),
        CONSTRAINT [FK_UserLevels_Levels_LevelId] FOREIGN KEY ([LevelId]) REFERENCES [dbo].[Levels] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_UserLevels_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([Id]) ON DELETE NO ACTION
    );
END
GO

IF OBJECT_ID(N'[dbo].[LessonVocabularies]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[LessonVocabularies] (
        [Id] int NOT NULL IDENTITY,
        [LessonId] int NOT NULL,
        [Word] nvarchar(100) NOT NULL,
        [Phonetic] nvarchar(100) NULL,
        [PartOfSpeech] nvarchar(30) NULL,
        [MeaningVi] nvarchar(300) NOT NULL,
        [ExampleSentence] nvarchar(500) NULL,
        [AudioUrl] nvarchar(500) NULL,
        [SortOrder] int NOT NULL,
        CONSTRAINT [PK_LessonVocabularies] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_LessonVocabularies_Lessons_LessonId] FOREIGN KEY ([LessonId]) REFERENCES [dbo].[Lessons] ([Id]) ON DELETE NO ACTION
    );
END
GO

IF OBJECT_ID(N'[dbo].[Tests]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Tests] (
        [Id] int NOT NULL IDENTITY,
        [CourseId] int NULL,
        [LevelId] int NULL,
        [LessonId] int NULL,
        [Title] nvarchar(250) NOT NULL,
        [Description] nvarchar(1000) NULL,
        [ExamType] int NOT NULL,
        [TestType] int NOT NULL,
        [TimeLimitMinutes] int NOT NULL,
        [TotalQuestions] int NOT NULL,
        [PassScore] int NULL,
        [IsPublished] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAt] datetime2 NULL,
        CONSTRAINT [PK_Tests] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Tests_Courses_CourseId] FOREIGN KEY ([CourseId]) REFERENCES [dbo].[Courses] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Tests_Lessons_LessonId] FOREIGN KEY ([LessonId]) REFERENCES [dbo].[Lessons] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Tests_Levels_LevelId] FOREIGN KEY ([LevelId]) REFERENCES [dbo].[Levels] ([Id]) ON DELETE NO ACTION
    );
END
GO

IF OBJECT_ID(N'[dbo].[QuestionGroups]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[QuestionGroups] (
        [Id] int NOT NULL IDENTITY,
        [TestId] int NOT NULL,
        [PartNumber] tinyint NOT NULL,
        [Skill] int NOT NULL,
        [Title] nvarchar(200) NULL,
        [Directions] nvarchar(500) NULL,
        [PassageContent] nvarchar(max) NULL,
        [AudioUrl] nvarchar(500) NULL,
        [ImageUrl] nvarchar(500) NULL,
        [Transcript] nvarchar(max) NULL,
        [SortOrder] int NOT NULL,
        CONSTRAINT [PK_QuestionGroups] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_QuestionGroups_Tests_TestId] FOREIGN KEY ([TestId]) REFERENCES [dbo].[Tests] ([Id]) ON DELETE NO ACTION
    );
END
GO

IF OBJECT_ID(N'[dbo].[Sections]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Sections] (
        [Id] int NOT NULL IDENTITY,
        [LessonId] int NOT NULL,
        [Title] nvarchar(200) NOT NULL,
        [SectionType] int NOT NULL,
        [VideoUrl] nvarchar(500) NULL,
        [TheoryContent] nvarchar(max) NULL,
        [PracticeTestId] int NULL,
        [DurationSeconds] int NOT NULL,
        [SortOrder] int NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [IsDeleted] bit NOT NULL,
        [DeletedAt] datetime2 NULL,
        CONSTRAINT [PK_Sections] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Sections_Lessons_LessonId] FOREIGN KEY ([LessonId]) REFERENCES [dbo].[Lessons] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Sections_Tests_PracticeTestId] FOREIGN KEY ([PracticeTestId]) REFERENCES [dbo].[Tests] ([Id]) ON DELETE NO ACTION
    );
END
GO

IF OBJECT_ID(N'[dbo].[TestResults]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TestResults] (
        [Id] int NOT NULL IDENTITY,
        [UserId] int NOT NULL,
        [TestId] int NOT NULL,
        [Mode] int NOT NULL,
        [TotalQuestions] int NOT NULL,
        [CorrectCount] int NOT NULL,
        [ListeningCorrect] int NOT NULL,
        [ReadingCorrect] int NOT NULL,
        [ListeningScore] int NOT NULL,
        [ReadingScore] int NOT NULL,
        [TotalScore] int NOT NULL,
        [DurationSeconds] int NOT NULL,
        [IsPassed] bit NOT NULL,
        [StartedAt] datetime2 NOT NULL,
        [SubmittedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_TestResults] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_TestResults_Tests_TestId] FOREIGN KEY ([TestId]) REFERENCES [dbo].[Tests] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_TestResults_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([Id]) ON DELETE NO ACTION
    );
END
GO

IF OBJECT_ID(N'[dbo].[Questions]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Questions] (
        [Id] int NOT NULL IDENTITY,
        [QuestionGroupId] int NOT NULL,
        [QuestionNumber] int NOT NULL,
        [QuestionType] int NOT NULL,
        [QuestionText] nvarchar(1000) NULL,
        [AudioUrl] nvarchar(500) NULL,
        [ImageUrl] nvarchar(500) NULL,
        [Explanation] nvarchar(max) NULL,
        CONSTRAINT [PK_Questions] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Questions_QuestionGroups_QuestionGroupId] FOREIGN KEY ([QuestionGroupId]) REFERENCES [dbo].[QuestionGroups] ([Id]) ON DELETE NO ACTION
    );
END
GO

IF OBJECT_ID(N'[dbo].[UserSectionProgresses]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[UserSectionProgresses] (
        [UserId] int NOT NULL,
        [SectionId] int NOT NULL,
        [IsCompleted] bit NOT NULL,
        [ProgressPercent] decimal(5,2) NOT NULL,
        [PlaybackPositionSeconds] int NOT NULL,
        [LastAccessedAt] datetime2 NOT NULL,
        [CompletedAt] datetime2 NULL,
        CONSTRAINT [PK_UserSectionProgresses] PRIMARY KEY ([UserId], [SectionId]),
        CONSTRAINT [FK_UserSectionProgresses_Sections_SectionId] FOREIGN KEY ([SectionId]) REFERENCES [dbo].[Sections] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_UserSectionProgresses_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([Id]) ON DELETE NO ACTION
    );
END
GO

IF OBJECT_ID(N'[dbo].[Answers]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Answers] (
        [Id] int NOT NULL IDENTITY,
        [QuestionId] int NOT NULL,
        [OptionLabel] nvarchar(5) NOT NULL,
        [AnswerText] nvarchar(500) NOT NULL,
        [IsCorrect] bit NOT NULL,
        CONSTRAINT [PK_Answers] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Answers_Questions_QuestionId] FOREIGN KEY ([QuestionId]) REFERENCES [dbo].[Questions] ([Id]) ON DELETE NO ACTION
    );
END
GO

IF OBJECT_ID(N'[dbo].[TestAnswers]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[TestAnswers] (
        [Id] int NOT NULL IDENTITY,
        [TestResultId] int NOT NULL,
        [QuestionId] int NOT NULL,
        [SelectedAnswerId] int NULL,
        [IsCorrect] bit NOT NULL,
        [IsFlagged] bit NOT NULL,
        CONSTRAINT [PK_TestAnswers] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_TestAnswers_Answers_SelectedAnswerId] FOREIGN KEY ([SelectedAnswerId]) REFERENCES [dbo].[Answers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_TestAnswers_Questions_QuestionId] FOREIGN KEY ([QuestionId]) REFERENCES [dbo].[Questions] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_TestAnswers_TestResults_TestResultId] FOREIGN KEY ([TestResultId]) REFERENCES [dbo].[TestResults] ([Id]) ON DELETE NO ACTION
    );
END
GO

-- -----------------------------------------------------------------------------
-- 3. INDEXES (25 NON-CLUSTERED / UNIQUE / FILTERED / COVERING INDEXES)
-- -----------------------------------------------------------------------------

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Answers_QuestionId' AND object_id = OBJECT_ID(N'[dbo].[Answers]'))
    CREATE INDEX [IX_Answers_QuestionId] ON [dbo].[Answers] ([QuestionId]) INCLUDE ([OptionLabel], [IsCorrect]);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Courses_ExamType_Published' AND object_id = OBJECT_ID(N'[dbo].[Courses]'))
    CREATE INDEX [IX_Courses_ExamType_Published] ON [dbo].[Courses] ([ExamType], [IsPublished]) WHERE [IsDeleted] = 0;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_Courses_Slug_Active' AND object_id = OBJECT_ID(N'[dbo].[Courses]'))
    CREATE UNIQUE INDEX [UX_Courses_Slug_Active] ON [dbo].[Courses] ([Slug]) WHERE [IsDeleted] = 0;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Lessons_LevelId_SortOrder' AND object_id = OBJECT_ID(N'[dbo].[Lessons]'))
    CREATE INDEX [IX_Lessons_LevelId_SortOrder] ON [dbo].[Lessons] ([LevelId], [SortOrder]) WHERE [IsDeleted] = 0;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_LessonVocabularies_LessonId_SortOrder' AND object_id = OBJECT_ID(N'[dbo].[LessonVocabularies]'))
    CREATE INDEX [IX_LessonVocabularies_LessonId_SortOrder] ON [dbo].[LessonVocabularies] ([LessonId], [SortOrder]);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Levels_CourseId_SortOrder' AND object_id = OBJECT_ID(N'[dbo].[Levels]'))
    CREATE INDEX [IX_Levels_CourseId_SortOrder] ON [dbo].[Levels] ([CourseId], [SortOrder]) WHERE [IsDeleted] = 0;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_QuestionGroups_TestId_Part_Sort' AND object_id = OBJECT_ID(N'[dbo].[QuestionGroups]'))
    CREATE INDEX [IX_QuestionGroups_TestId_Part_Sort] ON [dbo].[QuestionGroups] ([TestId], [PartNumber], [SortOrder]);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Questions_GroupId_Number' AND object_id = OBJECT_ID(N'[dbo].[Questions]'))
    CREATE INDEX [IX_Questions_GroupId_Number] ON [dbo].[Questions] ([QuestionGroupId], [QuestionNumber]);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Sections_LessonId_SortOrder' AND object_id = OBJECT_ID(N'[dbo].[Sections]'))
    CREATE INDEX [IX_Sections_LessonId_SortOrder] ON [dbo].[Sections] ([LessonId], [SortOrder]) WHERE [IsDeleted] = 0;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Sections_PracticeTestId' AND object_id = OBJECT_ID(N'[dbo].[Sections]'))
    CREATE INDEX [IX_Sections_PracticeTestId] ON [dbo].[Sections] ([PracticeTestId]);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_TestAnswers_QuestionId' AND object_id = OBJECT_ID(N'[dbo].[TestAnswers]'))
    CREATE INDEX [IX_TestAnswers_QuestionId] ON [dbo].[TestAnswers] ([QuestionId]);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_TestAnswers_SelectedAnswerId' AND object_id = OBJECT_ID(N'[dbo].[TestAnswers]'))
    CREATE INDEX [IX_TestAnswers_SelectedAnswerId] ON [dbo].[TestAnswers] ([SelectedAnswerId]);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_TestAnswers_ResultId_QuestionId' AND object_id = OBJECT_ID(N'[dbo].[TestAnswers]'))
    CREATE UNIQUE INDEX [UX_TestAnswers_ResultId_QuestionId] ON [dbo].[TestAnswers] ([TestResultId], [QuestionId]);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_TestResults_TestId' AND object_id = OBJECT_ID(N'[dbo].[TestResults]'))
    CREATE INDEX [IX_TestResults_TestId] ON [dbo].[TestResults] ([TestId]);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_TestResults_UserId_SubmittedAt' AND object_id = OBJECT_ID(N'[dbo].[TestResults]'))
    CREATE INDEX [IX_TestResults_UserId_SubmittedAt] ON [dbo].[TestResults] ([UserId], [SubmittedAt] DESC);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_TestResults_UserId_TestId_SubmittedAt' AND object_id = OBJECT_ID(N'[dbo].[TestResults]'))
    CREATE INDEX [IX_TestResults_UserId_TestId_SubmittedAt] ON [dbo].[TestResults] ([UserId], [TestId], [SubmittedAt] DESC);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Tests_CourseId' AND object_id = OBJECT_ID(N'[dbo].[Tests]'))
    CREATE INDEX [IX_Tests_CourseId] ON [dbo].[Tests] ([CourseId]);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Tests_ExamType_TestType_Published' AND object_id = OBJECT_ID(N'[dbo].[Tests]'))
    CREATE INDEX [IX_Tests_ExamType_TestType_Published] ON [dbo].[Tests] ([ExamType], [TestType], [IsPublished]) WHERE [IsDeleted] = 0;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Tests_LessonId' AND object_id = OBJECT_ID(N'[dbo].[Tests]'))
    CREATE INDEX [IX_Tests_LessonId] ON [dbo].[Tests] ([LessonId]) WHERE [LessonId] IS NOT NULL AND [IsDeleted] = 0;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Tests_LevelId' AND object_id = OBJECT_ID(N'[dbo].[Tests]'))
    CREATE INDEX [IX_Tests_LevelId] ON [dbo].[Tests] ([LevelId]) WHERE [LevelId] IS NOT NULL AND [IsDeleted] = 0;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_UserLevels_LevelId' AND object_id = OBJECT_ID(N'[dbo].[UserLevels]'))
    CREATE INDEX [IX_UserLevels_LevelId] ON [dbo].[UserLevels] ([LevelId]);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_Users_Email_Active' AND object_id = OBJECT_ID(N'[dbo].[Users]'))
    CREATE UNIQUE INDEX [UX_Users_Email_Active] ON [dbo].[Users] ([Email]) WHERE [IsDeleted] = 0;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_Users_GoogleId_NotNull' AND object_id = OBJECT_ID(N'[dbo].[Users]'))
    CREATE UNIQUE INDEX [UX_Users_GoogleId_NotNull] ON [dbo].[Users] ([GoogleId]) WHERE [GoogleId] IS NOT NULL AND [IsDeleted] = 0;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_UserSectionProgresses_SectionId' AND object_id = OBJECT_ID(N'[dbo].[UserSectionProgresses]'))
    CREATE INDEX [IX_UserSectionProgresses_SectionId] ON [dbo].[UserSectionProgresses] ([SectionId]);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_UserSectionProgresses_UserId_Completed' AND object_id = OBJECT_ID(N'[dbo].[UserSectionProgresses]'))
    CREATE INDEX [IX_UserSectionProgresses_UserId_Completed] ON [dbo].[UserSectionProgresses] ([UserId], [IsCompleted]) INCLUDE ([SectionId], [CompletedAt]);
GO
