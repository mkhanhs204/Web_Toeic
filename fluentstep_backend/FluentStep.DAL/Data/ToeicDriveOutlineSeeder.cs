using FluentStep.DAL.Models;
using FluentStep.Shared.Enums;
using Microsoft.EntityFrameworkCore;

namespace FluentStep.DAL.Data;

public class DriveOutlineSeedResult
{
    public int CourseId { get; set; }
    public string CourseTitle { get; set; } = string.Empty;
    public int LevelsCreated { get; set; }
    public int LessonsCreated { get; set; }
    public int LessonsMoved { get; set; }
    public int SectionsCreated { get; set; }
    public int TestsCreated { get; set; }
    public int LegacyItemsCleaned { get; set; }
}

public static class ToeicDriveOutlineSeeder
{
    private record SectionSeed(string Title, string VideoUrl = "", int DurationSeconds = 900);
    private record LessonSeed(
        int DayNumber,
        SkillType Skill,
        string Title,
        string LegacyTitle,
        int EstimatedMinutes,
        SectionSeed[] Sections);
    private record TestSeed(string Title, TestType TestType, int TimeLimitMinutes, int? PassScore, string Description);
    private record LevelSeed(
        int TargetScore,
        int Difficulty,
        int SortOrder,
        string Title,
        string Description,
        LessonSeed[] Lessons,
        TestSeed[] Tests);

    private static readonly HashSet<string> LegacyMonolithicLevelTitles = new(StringComparer.OrdinalIgnoreCase)
    {
        "Level 1: Nền tảng Toeic 0 - 300+",
        "Level 2: Trung cấp Toeic 300 - 600+",
        "Level 3: Chuyên Sâu Toeic 800+",
        "Chặng 1: Nền tảng TOEIC (0 - 300+)",
        "Chặng 2: Trung cấp TOEIC (300 - 600+)",
        "Chặng 3: Chuyên sâu TOEIC (600 - 800+)"
    };

    private static readonly HashSet<string> LegacyGarbageLessonTitles = new(StringComparer.OrdinalIgnoreCase)
    {
        "Lesson 1: INTRODUCTION",
        "Lesson 2: Danh từ",
        "Lesson 3: Động từ",
        "Lesson 4: Đại từ",
        "Lesson 5: Tính từ và trạng từ",
        "Lesson 6: Giới từ",
        "Lesson 7: Các mẫu câu",
        "Bài 5: Angular Framework",
        "Bài 6: RESTful API",
        "Bài 7: Database và SQL",
        "Bài 8: Authentication & Authorization",
        "Bài 9: Advanced Angular Patterns",
        "Bài 10: Performance Optimization",
        "Bài 11: Deployment và CI/CD",
        "Bài 12: Security Best Practices",
        "Lesson 1: Giới thiệu lộ trình & Cấu trúc câu",
        "Lesson 3: Động từ & Các thì cơ bản",
        "Lesson 7: Bổ ngữ & Các mẫu câu TOEIC",
        "Lesson 8: Chiến thuật Part 1 — Mô tả tranh",
        "Lesson 9: Chiến thuật Part 2 — Hỏi & Đáp",
        "Lesson 10: Part 5 — Bẫy Từ loại & Chia thì",
        "Lesson 11: Từ vựng TOEIC chủ đề Văn phòng & Nhân sự",
        "Lesson 12: Part 3 & 4 — Paraphrase và Câu hỏi biểu đồ",
        "Lesson 13: Part 6 — Điền câu vào đoạn văn",
        "Lesson 14: Part 7 — Đọc hiểu đoạn đơn & Đa đoạn",
        "Lesson 15: Chiến thuật phân bổ 120 phút phòng thi thật"
    };

    public static async Task<DriveOutlineSeedResult> SeedAsync(FsaDbContext context, CancellationToken ct = default)
    {
        var result = new DriveOutlineSeedResult();

        bool ownsTransaction = context.Database.CurrentTransaction is null;
        var transaction = ownsTransaction
            ? await context.Database.BeginTransactionAsync(ct)
            : null;
        try
        {
            // 1. Find or create primary TOEIC course
            var course = await context.Courses
                .OrderBy(c => c.Id)
                .FirstOrDefaultAsync(c => c.ExamType == ExamType.Toeic, ct)
                ?? await context.Courses.OrderBy(c => c.Id).FirstOrDefaultAsync(ct);

            if (course is null)
            {
                course = new Course
                {
                    Title = "Khóa học TOEIC Listening & Reading (0 → 800+)",
                    Slug = "toeic-prep-0-800",
                    Description = "Lộ trình tự học TOEIC 2 kỹ năng chuẩn 3 chặng × 8 học phần chuyên biệt (Ngữ pháp/Reading • Từ vựng • Listening).",
                    ThumbnailUrl = "toeic.png",
                    ExamType = ExamType.Toeic,
                    IsPublished = true
                };
                await context.Courses.AddAsync(course, ct);
                await context.SaveChangesAsync(ct);
            }

            result.CourseId = course.Id;
            result.CourseTitle = course.Title;

            // 2. Load all existing non-deleted levels, lessons (+sections), and level-tests in this course
            var existingLevels = await context.Levels
                .Where(l => l.CourseId == course.Id)
                .OrderBy(l => l.SortOrder)
                .ThenBy(l => l.Id)
                .ToListAsync(ct);

            var existingLevelIds = existingLevels.Select(l => l.Id).ToList();

            var allCourseLessons = await context.Lessons
                .Include(l => l.Sections)
                .Where(l => existingLevelIds.Contains(l.LevelId))
                .OrderBy(l => l.Id)
                .ToListAsync(ct);

            var allCourseLevelTests = await context.Tests
                .Where(t => t.CourseId == course.Id && t.LessonId == null)
                .OrderBy(t => t.Id)
                .ToListAsync(ct);

            var outline = BuildOutline();
            var canonicalLevelIds = new HashSet<int>();
            var canonicalLessonIds = new HashSet<int>();
            var firstModuleByTargetScore = new Dictionary<int, Level>();
            var lastModuleByTargetScore = new Dictionary<int, Level>();

            // 3. Upsert the 8 canonical modular Levels and re-parent/create all 91 Lessons + 15 Tests
            foreach (var levelSpec in outline)
            {
                var level = existingLevels.FirstOrDefault(l =>
                    string.Equals(l.Title.Trim(), levelSpec.Title, StringComparison.OrdinalIgnoreCase));

                if (level is null)
                {
                    level = new Level
                    {
                        CourseId = course.Id,
                        Title = levelSpec.Title,
                        Description = levelSpec.Description,
                        Difficulty = levelSpec.Difficulty,
                        TargetScore = levelSpec.TargetScore,
                        SortOrder = levelSpec.SortOrder,
                        IsActive = true
                    };
                    await context.Levels.AddAsync(level, ct);
                    await context.SaveChangesAsync(ct);
                    existingLevels.Add(level);
                    result.LevelsCreated++;
                }
                else
                {
                    level.Description = levelSpec.Description;
                    level.Difficulty = levelSpec.Difficulty;
                    level.TargetScore = levelSpec.TargetScore;
                    level.SortOrder = levelSpec.SortOrder;
                    level.IsActive = true;
                }

                canonicalLevelIds.Add(level.Id);
                if (!firstModuleByTargetScore.ContainsKey(levelSpec.TargetScore))
                    firstModuleByTargetScore[levelSpec.TargetScore] = level;
                lastModuleByTargetScore[levelSpec.TargetScore] = level;

                for (int i = 0; i < levelSpec.Lessons.Length; i++)
                {
                    var lessonSpec = levelSpec.Lessons[i];
                    var desiredSort = i + 1;

                    var lesson = allCourseLessons.FirstOrDefault(l =>
                        !canonicalLessonIds.Contains(l.Id) &&
                        !string.IsNullOrWhiteSpace(lessonSpec.LegacyTitle) &&
                        string.Equals(l.Title.Trim(), lessonSpec.LegacyTitle, StringComparison.OrdinalIgnoreCase))
                        ?? allCourseLessons.FirstOrDefault(l =>
                            !canonicalLessonIds.Contains(l.Id) &&
                            string.Equals(l.Title.Trim(), lessonSpec.Title, StringComparison.OrdinalIgnoreCase));

                    if (lesson is null)
                    {
                        lesson = new Lesson
                        {
                            LevelId = level.Id,
                            DayNumber = lessonSpec.DayNumber,
                            Skill = lessonSpec.Skill,
                            Title = lessonSpec.Title,
                            EstimatedMinutes = lessonSpec.EstimatedMinutes,
                            SortOrder = desiredSort
                        };
                        await context.Lessons.AddAsync(lesson, ct);
                        await context.SaveChangesAsync(ct);
                        allCourseLessons.Add(lesson);
                        result.LessonsCreated++;
                    }
                    else
                    {
                        bool changedLevel = lesson.LevelId != level.Id;
                        lesson.LevelId = level.Id;
                        lesson.Title = lessonSpec.Title;
                        lesson.DayNumber = lessonSpec.DayNumber;
                        lesson.Skill = lessonSpec.Skill;
                        lesson.EstimatedMinutes = lessonSpec.EstimatedMinutes;
                        lesson.SortOrder = desiredSort;
                        if (changedLevel)
                            result.LessonsMoved++;
                    }

                    canonicalLessonIds.Add(lesson.Id);

                    var existingSections = lesson.Sections?.ToList() ?? new List<Section>();
                    int nextSecSort = existingSections.Count > 0 ? existingSections.Max(s => s.SortOrder) : 0;

                    foreach (var secSpec in lessonSpec.Sections)
                    {
                        var existingSec = existingSections.FirstOrDefault(s =>
                            string.Equals(s.Title.Trim(), secSpec.Title, StringComparison.OrdinalIgnoreCase));

                        if (existingSec is null)
                        {
                            nextSecSort++;
                            var sec = new Section
                            {
                                LessonId = lesson.Id,
                                Title = secSpec.Title,
                                SectionType = SectionType.Video,
                                VideoUrl = secSpec.VideoUrl,
                                DocumentUrl = null,
                                TheoryContent = string.Empty,
                                DurationSeconds = secSpec.DurationSeconds,
                                SortOrder = nextSecSort
                            };
                            await context.Sections.AddAsync(sec, ct);
                            existingSections.Add(sec);
                            result.SectionsCreated++;
                        }
                        else if (string.IsNullOrWhiteSpace(existingSec.VideoUrl) &&
                                 !string.IsNullOrWhiteSpace(secSpec.VideoUrl))
                        {
                            existingSec.VideoUrl = secSpec.VideoUrl;
                        }
                    }

                    await context.SaveChangesAsync(ct);
                }

                // Upsert & re-parent level tests into the exact module they belong to
                foreach (var testSpec in levelSpec.Tests)
                {
                    var existingTest = allCourseLevelTests.FirstOrDefault(t =>
                        string.Equals(t.Title.Trim(), testSpec.Title, StringComparison.OrdinalIgnoreCase));

                    if (existingTest is null)
                    {
                        var test = new Test
                        {
                            CourseId = course.Id,
                            LevelId = level.Id,
                            LessonId = null,
                            Title = testSpec.Title,
                            Description = testSpec.Description,
                            DocumentUrl = null,
                            ExamType = ExamType.Toeic,
                            TestType = testSpec.TestType,
                            TimeLimitMinutes = testSpec.TimeLimitMinutes,
                            TotalQuestions = 0,
                            PassScore = testSpec.PassScore,
                            IsPublished = true
                        };
                        await context.Tests.AddAsync(test, ct);
                        allCourseLevelTests.Add(test);
                        result.TestsCreated++;
                    }
                    else
                    {
                        existingTest.LevelId = level.Id;
                        existingTest.Description = testSpec.Description;
                        existingTest.TestType = testSpec.TestType;
                        existingTest.TimeLimitMinutes = testSpec.TimeLimitMinutes;
                        existingTest.PassScore = testSpec.PassScore;
                    }
                }

                await context.SaveChangesAsync(ct);
            }

            // 4. Clean up old monolithic levels & legacy template garbage lessons safely via Soft Delete
            var nowUtc = DateTime.UtcNow;
            var legacyMonolithicLevels = existingLevels
                .Where(l => !canonicalLevelIds.Contains(l.Id) &&
                            LegacyMonolithicLevelTitles.Contains(l.Title.Trim()))
                .ToList();

            var legacyLevelIdSet = legacyMonolithicLevels.Select(l => l.Id).ToHashSet();
            var allCanonicalTitles = outline
                .SelectMany(o => o.Lessons)
                .SelectMany(ls => new[] { ls.Title, ls.LegacyTitle })
                .Where(t => !string.IsNullOrWhiteSpace(t))
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            foreach (var lesson in allCourseLessons)
            {
                if (canonicalLessonIds.Contains(lesson.Id))
                    continue;

                if (LegacyGarbageLessonTitles.Contains(lesson.Title.Trim()) ||
                    allCanonicalTitles.Contains(lesson.Title.Trim()))
                {
                    lesson.IsDeleted = true;
                    lesson.DeletedAt = nowUtc;
                    if (lesson.Sections != null)
                    {
                        foreach (var sec in lesson.Sections)
                        {
                            sec.IsDeleted = true;
                            sec.DeletedAt = nowUtc;
                        }
                    }
                    result.LegacyItemsCleaned++;
                }
                else if (legacyLevelIdSet.Contains(lesson.LevelId))
                {
                    // Preserve any user-created custom lesson by moving it to the matching stage's first module
                    var oldLv = legacyMonolithicLevels.First(l => l.Id == lesson.LevelId);
                    var targetScore = NormalizeTargetScore(oldLv.TargetScore, oldLv.Difficulty);
                    if (firstModuleByTargetScore.TryGetValue(targetScore, out var fallbackModule))
                    {
                        lesson.LevelId = fallbackModule.Id;
                        result.LessonsMoved++;
                    }
                }
            }

            // Preserve any custom level tests that were attached to old monolithic levels
            foreach (var test in allCourseLevelTests)
            {
                if (test.LevelId.HasValue && legacyLevelIdSet.Contains(test.LevelId.Value))
                {
                    var oldLv = legacyMonolithicLevels.First(l => l.Id == test.LevelId.Value);
                    var targetScore = NormalizeTargetScore(oldLv.TargetScore, oldLv.Difficulty);
                    if (lastModuleByTargetScore.TryGetValue(targetScore, out var fallbackModule))
                    {
                        test.LevelId = fallbackModule.Id;
                    }
                }
            }

            foreach (var oldLv in legacyMonolithicLevels)
            {
                oldLv.IsActive = false;
                oldLv.IsDeleted = true;
                oldLv.DeletedAt = nowUtc;
                result.LegacyItemsCleaned++;
            }

            await context.SaveChangesAsync(ct);
            if (transaction is not null)
                await transaction.CommitAsync(ct);
            return result;
        }
        catch
        {
            if (transaction is not null)
                await transaction.RollbackAsync(ct);
            throw;
        }
        finally
        {
            if (transaction is not null)
                await transaction.DisposeAsync();
        }
    }

    private static int NormalizeTargetScore(int targetScore, int difficulty)
    {
        if (targetScore >= 750 || difficulty >= 3) return 800;
        if (targetScore >= 500 || difficulty == 2) return 600;
        return 300;
    }

    public static async Task<int> BackfillMissingVideoUrlsAsync(FsaDbContext context, CancellationToken ct = default)
    {
        var videoBySectionTitle = BuildOutline()
            .SelectMany(lv => lv.Lessons)
            .SelectMany(ls => ls.Sections)
            .Where(s => !string.IsNullOrWhiteSpace(s.VideoUrl))
            .GroupBy(s => s.Title.Trim(), StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First().VideoUrl, StringComparer.OrdinalIgnoreCase);

        if (videoBySectionTitle.Count == 0)
            return 0;

        var emptySections = await context.Sections
            .Where(s => string.IsNullOrEmpty(s.VideoUrl))
            .ToListAsync(ct);

        int updated = 0;
        foreach (var sec in emptySections)
        {
            if (videoBySectionTitle.TryGetValue(sec.Title.Trim(), out var videoUrl))
            {
                sec.VideoUrl = videoUrl;
                updated++;
            }
        }

        if (updated > 0)
        {
            await context.SaveChangesAsync(ct);
        }

        return updated;
    }

    private static LevelSeed[] BuildOutline() =>
    [
        // ============================================================
        // CHẶNG 1: NỀN TẢNG TOEIC (0 - 300+) — 2 HỌC PHẦN (35 NGÀY)
        // ============================================================
        new LevelSeed(
            TargetScore: 300,
            Difficulty: 1,
            SortOrder: 1,
            Title: "Chặng 1 • Ngữ pháp Nền tảng (Ngữ pháp Plus)",
            Description: "Học phần 1.1 (Ngày 1–14): Xây chắc 7 chuyên đề ngữ pháp cốt lõi (Danh từ, Động từ & 4 thì cơ bản, Đại từ, Tính từ/Trạng từ, Giới từ, Mẫu câu) kèm 4 Mini Test.",
            Lessons:
            [
                new(1, SkillType.Grammar,
                    "Lesson 1: Giới thiệu chung & Phương pháp học",
                    "[Ngữ pháp Plus] Lesson 1: Giới thiệu chung & Phương pháp học",
                    25, [
                    new("Section 1: Giới thiệu khóa học & Cấu trúc bài thi TOEIC", "https://youtu.be/Mzf34Ffe1Lo"),
                    new("Section 2: Phương pháp học & Nền tảng câu tiếng Anh", "https://youtu.be/uEAnZHNiSgs")
                ]),
                new(2, SkillType.Grammar,
                    "Lesson 2: Danh từ (Nouns)",
                    "[Ngữ pháp Plus] Lesson 2: Danh từ (Nouns)",
                    40, [
                    new("Section 1: Các loại danh từ", "https://youtu.be/7Wnm9mINLE8"),
                    new("Section 2: Danh từ đếm được và không đếm được", "https://youtu.be/XAgxQMEvvWo"),
                    new("Section 3: Danh từ sở hữu cách", "https://youtu.be/le88LbkoEtE"),
                    new("Section 4: Hạn định từ", "https://youtu.be/oOROcAzLF1o")
                ]),
                new(4, SkillType.Grammar,
                    "Lesson 3: Động từ (Verbs)",
                    "[Ngữ pháp Plus] Lesson 3: Động từ (Verbs)",
                    50, [
                    new("Section 1: Các loại động từ", "https://youtu.be/8j4meUV46ds"),
                    new("Section 2: Thì hiện tại đơn", "https://youtu.be/TvsEu2v_v8g"),
                    new("Section 3: Thì hiện tại tiếp diễn", "https://youtu.be/MqrC4RU9iQs"),
                    new("Section 4: Thì quá khứ đơn", "https://youtu.be/Me-YRvsluXc"),
                    new("Section 5: Thì tương lai đơn", "https://youtu.be/3VT-g3z7dxs"),
                    new("Section 6: Danh động từ và Động từ nguyên thể", "https://youtu.be/p0M2d28x9C8"),
                    new("Section 7: Tổng ôn Động từ", "https://youtu.be/8iaIVxKkGDI")
                ]),
                new(6, SkillType.Grammar,
                    "Lesson 4: Đại từ (Pronouns)",
                    "[Ngữ pháp Plus] Lesson 4: Đại từ (Pronouns)",
                    35, [
                    new("Section 1: Đại từ nhân xưng", "https://youtu.be/n9571uxGfl4"),
                    new("Section 2: Tính từ sở hữu và Đại từ sở hữu", "https://youtu.be/WZhhBNPncG8"),
                    new("Section 3: Đại từ phản thân", "https://youtu.be/1PU7f8FtoQ4")
                ]),
                new(8, SkillType.Grammar,
                    "Lesson 5: Tính từ và Trạng từ",
                    "[Ngữ pháp Plus] Lesson 5: Tính từ và Trạng từ",
                    45, [
                    new("Section 1: Tính từ", "https://youtu.be/BnD0fD5MxbQ"),
                    new("Section 2: Thứ tự tính từ", "https://youtu.be/D1wMB1uDicY"),
                    new("Section 3: Trạng từ", "https://youtu.be/rOeQGLeKoBE"),
                    new("Section 4: Vị trí trạng từ", "https://youtu.be/gTvItFryUM8"),
                    new("Section 5: So sánh tính từ và trạng từ", "https://youtu.be/cB8o6vuyOhI")
                ]),
                new(9, SkillType.Grammar,
                    "Lesson 6: Giới từ (Prepositions)",
                    "[Ngữ pháp Plus] Lesson 6: Giới từ (Prepositions)",
                    30, [
                    new("Section 1: Giới từ chỉ địa điểm", "https://youtu.be/V98rwlo9Wkw"),
                    new("Section 2: Giới từ chỉ thời gian", "https://youtu.be/T0MDRzPJvrc")
                ]),
                new(11, SkillType.Grammar,
                    "Lesson 7: Các mẫu câu cơ bản",
                    "[Ngữ pháp Plus] Lesson 7: Các mẫu câu cơ bản",
                    35, [
                    new("Section 1: Bổ ngữ", "https://youtu.be/F7GY5yKYDiU"),
                    new("Section 2: Các loại câu trong tiếng Anh", "https://youtu.be/V98rwlo9Wkw"),
                    new("Section 3: Cấu trúc There & Chủ ngữ giả It", "https://youtu.be/hkDmIjafVd0")
                ])
            ],
            Tests:
            [
                new("Chặng 1 • Mini Test 1 (Ngữ pháp: Danh từ)", TestType.MiniTest, 15, 200, "Tương ứng MINI TEST 1 trong 01. Ngữ pháp Plus (Day 3)."),
                new("Chặng 1 • Mini Test 2 (Ngữ pháp: Động từ)", TestType.MiniTest, 15, 220, "Tương ứng MINI TEST 2 trong 01. Ngữ pháp Plus (Day 5)."),
                new("Chặng 1 • Mini Test 3 (Ngữ pháp: Đại từ)", TestType.MiniTest, 15, 250, "Tương ứng MINI TEST 3 trong 01. Ngữ pháp Plus (Day 7)."),
                new("Chặng 1 • Mini Test 4 (Tính từ, Trạng từ & Giới từ)", TestType.MiniTest, 15, 280, "Tương ứng MINI TEST 4 trong 01. Ngữ pháp Plus (Day 10).")
            ]
        ),

        new LevelSeed(
            TargetScore: 300,
            Difficulty: 1,
            SortOrder: 2,
            Title: "Chặng 1 • Từ vựng Cơ bản (25 chủ đề)",
            Description: "Học phần 1.2 (Ngày 16–34): 8 cụm từ vựng giao tiếp & công sở nền tảng (đủ 25 chủ đề gốc từ Drive) và bài Final Test Chặng 1.",
            Lessons:
            [
                new(16, SkillType.Vocabulary,
                    "Cụm 1: Mở đầu (Quốc gia, Số đếm, Tính từ)",
                    "[Từ vựng Cơ bản] Cụm 1: Mở đầu (Quốc gia, Số đếm, Tính từ)",
                    35, [
                    new("Bài 1: Quốc gia - Quốc tịch", "https://youtu.be/3p_ZP-qPkoU"),
                    new("Bài 2: Số đếm (Phần 1)", "https://youtu.be/YD0J8ZQ3dzQ"),
                    new("Bài 2: Số đếm (Phần 2)", "https://youtu.be/h4u0c_1bMCY"),
                    new("Bài 3: Các tính từ phổ biến", "https://youtu.be/RR9hkI7UNwI")
                ]),
                new(17, SkillType.Vocabulary,
                    "Cụm 2: Thế giới tự nhiên",
                    "[Từ vựng Cơ bản] Cụm 2: Thế giới tự nhiên",
                    35, [
                    new("Bài 4: Thời tiết", "https://youtu.be/LUUhhtjTC6g"),
                    new("Bài 5: Động vật (Phần 1)", "https://youtu.be/GP8B6Fq7JHo"),
                    new("Bài 5: Động vật (Phần 2)", "https://youtu.be/gObIXLtbqto"),
                    new("Bài 6: Địa điểm", "https://youtu.be/Uzx-jBp9BJk")
                ]),
                new(19, SkillType.Vocabulary,
                    "Cụm 3: Hoạt động hàng ngày",
                    "[Từ vựng Cơ bản] Cụm 3: Hoạt động hàng ngày",
                    30, [
                    new("Bài 7: Hoạt động hàng ngày (Phần 1)", "https://youtu.be/sPtMuZpWSpw"),
                    new("Bài 7: Hoạt động hàng ngày (Phần 2)", "https://youtu.be/Jaxc0eApwoE"),
                    new("Bài 7: Hoạt động hàng ngày (Phần 3)", "https://youtu.be/suVCaw9_P8U")
                ]),
                new(20, SkillType.Vocabulary,
                    "Cụm 4: Gia đình & Đồ ăn thức uống",
                    "[Từ vựng Cơ bản] Cụm 4: Gia đình & Đồ ăn thức uống",
                    30, [
                    new("Bài 8: Gia phả (Phần 1)", "https://youtu.be/-Jv7kr0kA8E"),
                    new("Bài 8: Gia phả (Phần 2)", "https://youtu.be/C2g2rwEIjH8"),
                    new("Bài 9: Đồ ăn và Thức uống", "https://youtu.be/fudFhxq8noI")
                ]),
                new(22, SkillType.Vocabulary,
                    "Cụm 5: Kiến trúc, Nội thất & Sức khỏe",
                    "[Từ vựng Cơ bản] Cụm 5: Kiến trúc, Nội thất & Sức khỏe",
                    40, [
                    new("Bài 10: Mô tả căn nhà", "https://youtu.be/NTfXFLjbvNc"),
                    new("Bài 11: Mô tả căn phòng", "https://youtu.be/gX03h06Sir8"),
                    new("Bài 12: Cơ thể con người", "https://youtu.be/Qfs7k_PoRgE"),
                    new("Bài 13: Sức khỏe con người", "https://youtu.be/TBoa2g3Kk-c")
                ]),
                new(25, SkillType.Vocabulary,
                    "Cụm 6: Đời sống sinh viên & Thời gian rảnh rỗi",
                    "[Từ vựng Cơ bản] Cụm 6: Đời sống sinh viên & Thời gian rảnh rỗi",
                    50, [
                    new("Bài 14: Hoạt động giải trí", "https://youtu.be/jcInPZ0klB0"),
                    new("Bài 15: Mua sắm", "https://youtu.be/f7fBlvZLSjM"),
                    new("Bài 16: Học tập", "https://youtu.be/zsqlE7DknJo"),
                    new("Bài 17: Du lịch và Các kì nghỉ", "https://youtu.be/UyVopsMPnHM"),
                    new("Bài 18: Âm nhạc và Phim ảnh", "https://youtu.be/cl2KIG6Ltdc"),
                    new("Bài 19: Thể thao", "https://youtu.be/3hY0r1DrLb4")
                ]),
                new(28, SkillType.Vocabulary,
                    "Cụm 7: Công việc, Giao thông & Trang phục",
                    "[Từ vựng Cơ bản] Cụm 7: Công việc, Giao thông & Trang phục",
                    30, [
                    new("Bài 20: Công việc và Đồng nghiệp", "https://youtu.be/xc4Uy9hV3zE"),
                    new("Bài 21: Phương tiện giao thông", "https://youtu.be/BQAa81NoM4k"),
                    new("Bài 22: Trang phục", "https://youtu.be/DjLRdpnC4_E")
                ]),
                new(29, SkillType.Vocabulary,
                    "Cụm 8: Công nghệ, Email & Telephone",
                    "[Từ vựng Cơ bản] Cụm 8: Công nghệ, Email & Telephone",
                    35, [
                    new("Bài 23: Technology and Communications", "https://youtu.be/vPPFdpaBWB0"),
                    new("Bài 24: Email", "https://youtu.be/nSQZyCCqnrU"),
                    new("Bài 25: Telephone", "https://youtu.be/8a2f3f1ijyk")
                ])
            ],
            Tests:
            [
                new("Chặng 1 • Final Test Nền tảng (0 - 300+)", TestType.LevelCheckpoint, 30, 300, "Kiểm tra cuối chặng Nền tảng (MINI TEST 5 / Final Test Day 33).")
            ]
        ),

        // ============================================================
        // CHẶNG 2: TRUNG CẤP TOEIC (300 - 600+) — 3 HỌC PHẦN (49 NGÀY)
        // ============================================================
        new LevelSeed(
            TargetScore: 600,
            Difficulty: 2,
            SortOrder: 3,
            Title: "Chặng 2 • Ngữ pháp & Đọc hiểu (Reading Part 5–7)",
            Description: "Học phần 2.1: Hệ thống 13 bài ngữ pháp ứng dụng Part 5–6 (Từ loại, S-V, Bị động, Liên từ, Mệnh đề quan hệ) và kỹ năng đọc Scanning Part 7.",
            Lessons:
            [
                new(1, SkillType.General,
                    "Lesson 1: Giới thiệu khóa học & Phương pháp học TOEIC 600+",
                    "[TOEIC 600+] Lesson 1: Giới thiệu khóa học & Phương pháp học",
                    25, [
                    new("Section 1: Giới thiệu khóa học TOEIC 600+ (Phần 1)"),
                    new("Section 2: Giới thiệu khóa học TOEIC 600+ (Phần 2)")
                ]),
                new(4, SkillType.Reading,
                    "Lesson 3: Giới thiệu chung về Reading Part 5 & Cách làm bài",
                    "[TOEIC 600+] Lesson 3: Giới thiệu chung về Reading Part 5 & Cách làm bài",
                    30, [
                    new("Section 1: Reading — Giới thiệu chung về Part 5")
                ]),
                new(8, SkillType.Reading,
                    "Lesson 5: Reading Part 5 — Danh từ",
                    "[TOEIC 600+] Lesson 5: Reading Part 5 — Danh từ",
                    35, [
                    new("Section 1: Reading Danh từ (Phần 1)"),
                    new("Section 2: Reading Danh từ (Phần 2)")
                ]),
                new(12, SkillType.Reading,
                    "Lesson 7: Reading Part 5 — Đại từ",
                    "[TOEIC 600+] Lesson 7: Reading Part 5 — Đại từ",
                    35, [
                    new("Section 1: Reading Đại từ (Phần 1)"),
                    new("Section 2: Reading Đại từ (Phần 2)")
                ]),
                new(16, SkillType.Reading,
                    "Lesson 9: Reading Part 5 — Tính từ",
                    "[TOEIC 600+] Lesson 9: Reading Part 5 — Tính từ",
                    35, [
                    new("Section 1: Reading Tính từ (Phần 1)"),
                    new("Section 2: Reading Tính từ (Phần 2)")
                ]),
                new(20, SkillType.Reading,
                    "Lesson 11: Reading Part 5 — Trạng từ",
                    "[TOEIC 600+] Lesson 11: Reading Part 5 — Trạng từ",
                    35, [
                    new("Section 1: Reading Trạng từ (Phần 1)"),
                    new("Section 2: Reading Trạng từ (Phần 2)")
                ]),
                new(26, SkillType.Reading,
                    "Lesson 13: Reading Part 6 — Giới thiệu chung & Cách làm bài",
                    "[TOEIC 600+] Lesson 13: Reading Part 6 — Giới thiệu chung & Cách làm bài",
                    30, [
                    new("Section 1: Reading Part 6 — Giới thiệu chung")
                ]),
                new(30, SkillType.Reading,
                    "Lesson 15: Reading Part 6 — Hòa hợp Chủ ngữ & Động từ (S - V)",
                    "[TOEIC 600+] Lesson 15: Reading Part 6 — Hòa hợp Chủ ngữ & Động từ (S - V)",
                    30, [
                    new("Section 1: Reading — Hòa hợp S - V")
                ]),
                new(33, SkillType.Reading,
                    "Lesson 17: Reading Part 6 — Câu bị động",
                    "[TOEIC 600+] Lesson 17: Reading Part 6 — Câu bị động",
                    35, [
                    new("Section 1: Reading Câu bị động (Phần 1)"),
                    new("Section 2: Reading Câu bị động (Phần 2)")
                ]),
                new(35, SkillType.Reading,
                    "Lesson 19: Reading Part 6 — Liên từ",
                    "[TOEIC 600+] Lesson 19: Reading Part 6 — Liên từ",
                    35, [
                    new("Section 1: Liên từ kết hợp và Liên từ tương hỗ"),
                    new("Section 2: Liên từ phụ thuộc và Giới từ")
                ]),
                new(37, SkillType.Reading,
                    "Lesson 21: Reading Part 6 — Mệnh đề quan hệ",
                    "[TOEIC 600+] Lesson 21: Reading Part 6 — Mệnh đề quan hệ",
                    35, [
                    new("Section 1: Mệnh đề quan hệ (Phần 1)"),
                    new("Section 2: Mệnh đề quan hệ (Phần 2)")
                ]),
                new(39, SkillType.Reading,
                    "Lesson 23: Reading Part 7 — Giới thiệu chung",
                    "[TOEIC 600+] Lesson 23: Reading Part 7 — Giới thiệu chung",
                    30, [
                    new("Section 1: Giới thiệu về Reading Part 7")
                ]),
                new(41, SkillType.Reading,
                    "Lesson 25: Reading Part 7 — Kỹ năng Scanning",
                    "[TOEIC 600+] Lesson 25: Reading Part 7 — Kỹ năng Scanning",
                    30, [
                    new("Section 1: Reading Part 7 — Kỹ năng Scanning")
                ])
            ],
            Tests:
            [
                new("Chặng 2 • Progress Test 1 — Giữa kỳ Reading (Day 24)", TestType.MiniTest, 30, 500, "Tương ứng LESSON 13 PROGRESS TEST READING (Part 5).")
            ]
        ),

        new LevelSeed(
            TargetScore: 600,
            Difficulty: 2,
            SortOrder: 4,
            Title: "Chặng 2 • Từ vựng Trung cấp (10 chủ đề công sở)",
            Description: "Học phần 2.2: 10 chủ đề từ vựng kinh doanh & văn phòng cốt lõi (Hợp đồng, Bảo hành, Hội thảo, Nhân sự, Vận chuyển, Hóa đơn) kèm 2 Mini Test.",
            Lessons:
            [
                new(3, SkillType.Vocabulary,
                    "Lesson 2: Hợp đồng và Tiếp thị (Contracts & Marketing)",
                    "[Từ vựng Trung cấp] Lesson 2: Hợp đồng và Tiếp thị (Contracts & Marketing)",
                    30, [
                    new("Section 1: Học từ vựng qua video — Contracts & Marketing"),
                    new("Section 2: Mở rộng từ vựng qua bảng từ")
                ]),
                new(5, SkillType.Vocabulary,
                    "Lesson 3: Bảo hành & Kế hoạch kinh doanh (Warranties & Business Planning)",
                    "[Từ vựng Trung cấp] Lesson 3: Bảo hành & Kế hoạch kinh doanh (Warranties & Business Planning)",
                    30, [
                    new("Section 1: Học từ vựng qua video — Warranties & Business Planning"),
                    new("Section 2: Mở rộng từ vựng qua bảng từ")
                ]),
                new(7, SkillType.Vocabulary,
                    "Lesson 4: Hội thảo & Máy tính (Conferences & Computers)",
                    "[Từ vựng Trung cấp] Lesson 4: Hội thảo & Máy tính (Conferences & Computers)",
                    30, [
                    new("Section 1: Học từ vựng qua video — Conferences & Computers"),
                    new("Section 2: Mở rộng từ vựng qua bảng từ")
                ]),
                new(9, SkillType.Vocabulary,
                    "Lesson 5: Thiết bị & Thủ tục văn phòng (Office Technology & Procedures)",
                    "[Từ vựng Trung cấp] Lesson 5: Thiết bị & Thủ tục văn phòng (Office Technology & Procedures)",
                    30, [
                    new("Section 1: Học từ vựng qua video — Office Technology & Procedures"),
                    new("Section 2: Mở rộng từ vựng qua bảng từ")
                ]),
                new(11, SkillType.Vocabulary,
                    "Lesson 6: Điện tử & Thư tín (Electronics & Correspondence)",
                    "[Từ vựng Trung cấp] Lesson 6: Điện tử & Thư tín (Electronics & Correspondence)",
                    30, [
                    new("Section 1: Học từ vựng qua video — Electronics & Correspondence"),
                    new("Section 2: Mở rộng từ vựng qua bảng từ")
                ]),
                new(15, SkillType.Vocabulary,
                    "Lesson 7: Tuyển dụng, Nộp hồ sơ & Phỏng vấn",
                    "[Từ vựng Trung cấp] Lesson 7: Tuyển dụng, Nộp hồ sơ & Phỏng vấn",
                    30, [
                    new("Section 1: Học từ vựng qua video — Recruiting & Interviewing"),
                    new("Section 2: Mở rộng từ vựng qua bảng từ")
                ]),
                new(17, SkillType.Vocabulary,
                    "Lesson 8: Đào tạo, Tiền lương & Phúc lợi",
                    "[Từ vựng Trung cấp] Lesson 8: Đào tạo, Tiền lương & Phúc lợi",
                    30, [
                    new("Section 1: Học từ vựng qua video — Hiring, Training, Salaries & Benefits"),
                    new("Section 2: Mở rộng từ vựng qua bảng từ")
                ]),
                new(19, SkillType.Vocabulary,
                    "Lesson 9: Khuyến mãi, Lương hưu, Giải thưởng & Mua sắm",
                    "[Từ vựng Trung cấp] Lesson 9: Khuyến mãi, Lương hưu, Giải thưởng & Mua sắm",
                    30, [
                    new("Section 1: Học từ vựng qua video — Promotions, Pensions, Awards & Shopping"),
                    new("Section 2: Mở rộng từ vựng qua bảng từ")
                ]),
                new(21, SkillType.Vocabulary,
                    "Lesson 10: Đặt hàng vật tư & Vận chuyển (Ordering Supplies & Shipping)",
                    "[Từ vựng Trung cấp] Lesson 10: Đặt hàng vật tư & Vận chuyển (Ordering Supplies & Shipping)",
                    35, [
                    new("Section 1: Học từ vựng qua video (Part 1)"),
                    new("Section 2: Học từ vựng qua video (Part 2)"),
                    new("Section 3: Mở rộng từ vựng qua bảng từ")
                ]),
                new(23, SkillType.Vocabulary,
                    "Lesson 11: Hóa đơn & Hàng tồn kho (Invoices & Inventory)",
                    "[Từ vựng Trung cấp] Lesson 11: Hóa đơn & Hàng tồn kho (Invoices & Inventory)",
                    30, [
                    new("Section 1: Học từ vựng qua video — Invoices & Inventory"),
                    new("Section 2: Mở rộng từ vựng qua bảng từ")
                ])
            ],
            Tests:
            [
                new("Chặng 2 • Mini Test 1 — Từ vựng Trung cấp (Day 13)", TestType.MiniTest, 20, 450, "Tương ứng MINI TEST 1 (sau Lesson 6 Từ vựng Trung cấp)."),
                new("Chặng 2 • Mini Test 2 — Từ vựng Trung cấp (Day 25)", TestType.MiniTest, 20, 520, "Tương ứng MINI TEST 2 (sau Lesson 11 Từ vựng Trung cấp).")
            ]
        ),

        new LevelSeed(
            TargetScore: 600,
            Difficulty: 2,
            SortOrder: 5,
            Title: "Chặng 2 • Luyện nghe Thực chiến (Listening Part 1–4)",
            Description: "Học phần 2.3: 12 bài luyện nghe bài bản từ Part 1 (Tranh tả người/vật) → Part 2 (WH/What/Why/Yes-No) → Part 3–4 (Hội thoại & Bảng biểu) kèm Progress Test & Final Test 600+.",
            Lessons:
            [
                new(2, SkillType.Listening,
                    "Lesson 2: Listening Part 1 — Tranh tả người",
                    "[TOEIC 600+] Lesson 2: Listening Part 1 — Tranh tả người",
                    30, [
                    new("Section 1: Listening Part 1 — Tranh tả người")
                ]),
                new(6, SkillType.Listening,
                    "Lesson 4: Listening Part 2 — Câu hỏi WH và câu hỏi How",
                    "[TOEIC 600+] Lesson 4: Listening Part 2 — Câu hỏi WH và câu hỏi How",
                    30, [
                    new("Section 1: Listening Part 2 — Giới thiệu câu hỏi WH và How")
                ]),
                new(10, SkillType.Listening,
                    "Lesson 6: Listening Part 1 — Tranh tả vật",
                    "[TOEIC 600+] Lesson 6: Listening Part 1 — Tranh tả vật",
                    30, [
                    new("Section 1: Listening Part 1 — Tranh tả vật")
                ]),
                new(14, SkillType.Listening,
                    "Lesson 8: Listening Part 2 — 7 dạng câu hỏi What",
                    "[TOEIC 600+] Lesson 8: Listening Part 2 — 7 dạng câu hỏi What",
                    30, [
                    new("Section 1: Listening Part 2 — 7 dạng câu hỏi What")
                ]),
                new(18, SkillType.Listening,
                    "Lesson 10: Listening Part 1 — Tổng ôn tập",
                    "[TOEIC 600+] Lesson 10: Listening Part 1 — Tổng ôn tập",
                    30, [
                    new("Section 1: Listening — Tổng ôn tập Part 1")
                ]),
                new(22, SkillType.Listening,
                    "Lesson 12: Listening Part 2 — Câu hỏi Why & Câu hỏi lựa chọn",
                    "[TOEIC 600+] Lesson 12: Listening Part 2 — Câu hỏi Why & Câu hỏi lựa chọn",
                    30, [
                    new("Section 1: Listening — Câu hỏi Why và Câu hỏi lựa chọn")
                ]),
                new(28, SkillType.Listening,
                    "Lesson 14: Listening Part 2 — Câu hỏi Yes/No & Tips",
                    "[TOEIC 600+] Lesson 14: Listening Part 2 — Câu hỏi Yes/No & Tips",
                    30, [
                    new("Section 1: Listening Part 2 — Câu hỏi Yes/No & Mẹo trả lời")
                ]),
                new(32, SkillType.Listening,
                    "Lesson 16: Listening Part 3 — Giới thiệu chung",
                    "[TOEIC 600+] Lesson 16: Listening Part 3 — Giới thiệu chung",
                    30, [
                    new("Section 1: Listening — Giới thiệu về Part 3")
                ]),
                new(34, SkillType.Listening,
                    "Lesson 18: Listening Part 3 — Câu hỏi về nội dung",
                    "[TOEIC 600+] Lesson 18: Listening Part 3 — Câu hỏi về nội dung",
                    30, [
                    new("Section 1: Listening Part 3 — Câu hỏi nội dung")
                ]),
                new(36, SkillType.Listening,
                    "Lesson 20: Listening Part 3 — Câu hỏi trích dẫn",
                    "[TOEIC 600+] Lesson 20: Listening Part 3 — Câu hỏi trích dẫn",
                    30, [
                    new("Section 1: Listening Part 3 — Câu hỏi trích dẫn")
                ]),
                new(38, SkillType.Listening,
                    "Lesson 22: Listening Part 4 — Giới thiệu chung",
                    "[TOEIC 600+] Lesson 22: Listening Part 4 — Giới thiệu chung",
                    30, [
                    new("Section 1: Giới thiệu về Listening Part 4")
                ]),
                new(40, SkillType.Listening,
                    "Lesson 24: Listening Part 4 — Câu hỏi bảng biểu",
                    "[TOEIC 600+] Lesson 24: Listening Part 4 — Câu hỏi bảng biểu",
                    30, [
                    new("Section 1: Listening Part 4 — Câu hỏi bảng biểu")
                ])
            ],
            Tests:
            [
                new("Chặng 2 • Progress Test 1 — Giữa kỳ Listening (Day 24)", TestType.MiniTest, 30, 500, "Tương ứng LESSON 12 PROGRESS TEST LISTENING (Part 1 & Part 2)."),
                new("Chặng 2 • Final Test Trung cấp 300 - 600+ (Day 42)", TestType.LevelCheckpoint, 60, 600, "Tương ứng Progress Test 2 & Final Test cuối khóa TOEIC 600+.")
            ]
        ),

        // ============================================================
        // CHẶNG 3: CHUYÊN SÂU TOEIC (600 - 800+) — 3 HỌC PHẦN (60 NGÀY)
        // ============================================================
        new LevelSeed(
            TargetScore: 800,
            Difficulty: 3,
            SortOrder: 6,
            Title: "Chặng 3 • Ngữ pháp Nâng cao & Reading (Part 5–7)",
            Description: "Học phần 3.1: 13 bài ngữ pháp nâng cao (MĐQH rút gọn, Thể giả định, S-V nâng cao) và kỹ thuật đọc Part 6–7 (Paraphrasing, Điền câu, Skimming & Scanning nâng cao).",
            Lessons:
            [
                new(1, SkillType.General,
                    "Lesson 1: Giới thiệu chung & Phương pháp học TOEIC 800+",
                    "[TOEIC 800+] Lesson 1: Giới thiệu chung & Phương pháp học 800+",
                    25, [new("Section 1: Giới thiệu khóa TOEIC 800+ (L1)")]),
                new(5, SkillType.Reading,
                    "Lesson 3: Reading Part 5 & 6 — Mẹo ngữ pháp nâng cao tổng hợp",
                    "[TOEIC 800+] Lesson 3: Reading Part 5 & 6 — Mẹo ngữ pháp nâng cao tổng hợp",
                    35, [new("Section 1: Mẹo ngữ pháp nâng cao Part 5 & 6 (L3)")]),
                new(9, SkillType.Reading,
                    "Lesson 5: Reading Part 7 — Kỹ năng Skimming và Scanning",
                    "[TOEIC 800+] Lesson 5: Reading Part 7 — Kỹ năng Skimming và Scanning",
                    35, [new("Section 1: Skimming & Scanning Part 7 (L5)")]),
                new(13, SkillType.Reading,
                    "Lesson 7: Reading Part 5 & 6 — Vị trí trạng từ",
                    "[TOEIC 800+] Lesson 7: Reading Part 5 & 6 — Vị trí trạng từ",
                    30, [new("Section 1: Vị trí trạng từ Part 5 & 6 (L7)")]),
                new(19, SkillType.Reading,
                    "Lesson 10: Reading Part 7 — Paraphrasing",
                    "[TOEIC 800+] Lesson 10: Reading Part 7 — Paraphrasing",
                    35, [new("Section 1: Kỹ thuật Paraphrasing Part 7 (L10)")]),
                new(21, SkillType.Reading,
                    "Lesson 11: Reading Part 6 & 7 — Câu hỏi điền câu vào đoạn văn",
                    "[TOEIC 800+] Lesson 11: Reading Part 6 & 7 — Câu hỏi điền câu vào đoạn văn",
                    35, [new("Section 1: Điền câu vào đoạn văn Part 6 & 7 (L11)")]),
                new(25, SkillType.Reading,
                    "Lesson 13: Reading Part 5 — Mệnh đề quan hệ nâng cao",
                    "[TOEIC 800+] Lesson 13: Reading Part 5 — Mệnh đề quan hệ nâng cao",
                    40, [
                    new("Section 1: Mệnh đề quan hệ nâng cao (Phần A)"),
                    new("Section 2: Mệnh đề quan hệ nâng cao (Phần B)")
                ]),
                new(31, SkillType.Reading,
                    "Lesson 15: Reading Part 5 & 6 — Mệnh đề quan hệ rút gọn",
                    "[TOEIC 800+] Lesson 15: Reading Part 5 & 6 — Mệnh đề quan hệ rút gọn",
                    35, [new("Section 1: Mệnh đề quan hệ rút gọn (L15)")]),
                new(37, SkillType.Reading,
                    "Lesson 18: Part 5 & 6 — Thể giả định & Hòa hợp S-V nâng cao",
                    "[TOEIC 800+] Lesson 18: Part 5 & 6 — Thể giả định & Hòa hợp S-V nâng cao",
                    35, [new("Section 1: Thể giả định & Hòa hợp chủ vị nâng cao (L18)")]),
                new(41, SkillType.Reading,
                    "Lesson 20: Reading Part 6 — Câu hỏi từ vựng",
                    "[TOEIC 800+] Lesson 20: Reading Part 6 — Câu hỏi từ vựng",
                    35, [new("Section 1: Reading Part 6 — Câu hỏi từ vựng (L20)")]),
                new(43, SkillType.Reading,
                    "Lesson 21: Reading Part 7 — Skimming & Scanning nâng cao",
                    "[TOEIC 800+] Lesson 21: Reading Part 7 — Skimming & Scanning nâng cao",
                    40, [
                    new("Section 1: Skimming & Scanning nâng cao (Phần A)"),
                    new("Section 2: Skimming & Scanning nâng cao (Phần B)")
                ]),
                new(47, SkillType.Reading,
                    "Lesson 23: Ôn tập Reading Part 5 & 6",
                    "[TOEIC 800+] Lesson 23: Ôn tập Reading Part 5 & 6",
                    35, [new("Section 1: Tổng ôn Reading Part 5 & 6 (L23)")]),
                new(49, SkillType.Reading,
                    "Lesson 25: Ôn tập Reading Part 7 & Tổng ôn tập",
                    "[TOEIC 800+] Lesson 25: Ôn tập Reading Part 7 & Tổng ôn tập",
                    40, [new("Section 1: Tổng ôn Reading Part 7 (L25)")])
            ],
            Tests:
            [
                new("Chặng 3 • Mini Test 1 (Day 14)", TestType.MiniTest, 30, 650, "Mini Test 1 khóa TOEIC 600–800+."),
                new("Chặng 3 • Mini Test 2 (Day 26)", TestType.MiniTest, 30, 700, "Mini Test 2 khóa TOEIC 600–800+.")
            ]
        ),

        new LevelSeed(
            TargetScore: 800,
            Difficulty: 3,
            SortOrder: 7,
            Title: "Chặng 3 • Từ vựng Chuyên sâu (15 chủ đề)",
            Description: "Học phần 3.2: 15 chủ đề từ vựng nâng cao thường xuất hiện ở band 750–850+ (Tài chính, Thuế, Quản trị, Du lịch/Hàng không, Truyền thông, Y tế) kèm Mini Test 3.",
            Lessons:
            [
                new(2, SkillType.Vocabulary,
                    "Lesson 1: Banking and Accounting",
                    "[Từ vựng Chuyên sâu] Lesson 1: Banking and Accounting",
                    30, [new("Section 1: Từ vựng Banking and Accounting")]),
                new(4, SkillType.Vocabulary,
                    "Lesson 2: Investments và Taxes",
                    "[Từ vựng Chuyên sâu] Lesson 2: Investments và Taxes",
                    35, [new("Section 1: Investments (Video 1)"), new("Section 2: Taxes (Video 2)")]),
                new(6, SkillType.Vocabulary,
                    "Lesson 3: Financial Statements, Property & Departments",
                    "[Từ vựng Chuyên sâu] Lesson 3: Financial Statements, Property & Departments",
                    30, [new("Section 1: Báo cáo tài chính, Tài sản & Phòng ban")]),
                new(8, SkillType.Vocabulary,
                    "Lesson 4: Board Meetings, Committees & Quality Control",
                    "[Từ vựng Chuyên sâu] Lesson 4: Board Meetings, Committees & Quality Control",
                    30, [new("Section 1: Board Meetings & Quality Control")]),
                new(10, SkillType.Vocabulary,
                    "Lesson 5: Product Development, Renting & Leasing",
                    "[Từ vựng Chuyên sâu] Lesson 5: Product Development, Renting & Leasing",
                    30, [new("Section 1: Product Development & Renting/Leasing")]),
                new(16, SkillType.Vocabulary,
                    "Lesson 6: Selecting a Restaurant & Eating Out",
                    "[Từ vựng Chuyên sâu] Lesson 6: Selecting a Restaurant & Eating Out",
                    30, [new("Section 1: Chọn nhà hàng và Ăn ngoài")]),
                new(18, SkillType.Vocabulary,
                    "Lesson 7: Ordering Lunch & Cooking as a Career",
                    "[Từ vựng Chuyên sâu] Lesson 7: Ordering Lunch & Cooking as a Career",
                    30, [new("Section 1: Đặt đồ ăn trưa và Nghề nấu ăn")]),
                new(20, SkillType.Vocabulary,
                    "Lesson 8: Events & General Travel",
                    "[Từ vựng Chuyên sâu] Lesson 8: Events & General Travel",
                    30, [new("Section 1: Sự kiện và Du lịch tổng hợp")]),
                new(22, SkillType.Vocabulary,
                    "Lesson 9: Airlines & Trains",
                    "[Từ vựng Chuyên sâu] Lesson 9: Airlines & Trains",
                    30, [new("Section 1: Hàng không và Tàu")]),
                new(24, SkillType.Vocabulary,
                    "Lesson 10: Hotels & Car Rentals",
                    "[Từ vựng Chuyên sâu] Lesson 10: Hotels & Car Rentals",
                    30, [new("Section 1: Hotels & Car Rentals (L20 Vocab)")]),
                new(28, SkillType.Vocabulary,
                    "Lesson 11: Movies & Theater",
                    "[Từ vựng Chuyên sâu] Lesson 11: Movies & Theater",
                    30, [new("Section 1: Movies & Theater")]),
                new(30, SkillType.Vocabulary,
                    "Lesson 12: Music & Museums",
                    "[Từ vựng Chuyên sâu] Lesson 12: Music & Museums",
                    30, [new("Section 1: Âm nhạc và Bảo tàng")]),
                new(32, SkillType.Vocabulary,
                    "Lesson 13: Media & Doctor's Office",
                    "[Từ vựng Chuyên sâu] Lesson 13: Media & Doctor's Office",
                    30, [new("Section 1: Truyền thông và Phòng khám")]),
                new(34, SkillType.Vocabulary,
                    "Lesson 14: Dentist's Office & Health Insurance",
                    "[Từ vựng Chuyên sâu] Lesson 14: Dentist's Office & Health Insurance",
                    30, [new("Section 1: Nha sĩ và Bảo hiểm y tế")]),
                new(36, SkillType.Vocabulary,
                    "Lesson 15: Hospitals & Pharmacy",
                    "[Từ vựng Chuyên sâu] Lesson 15: Hospitals & Pharmacy",
                    30, [new("Section 1: Bệnh viện và Y dược")])
            ],
            Tests:
            [
                new("Chặng 3 • Mini Test 3 (Day 38)", TestType.MiniTest, 30, 760, "Mini Test 3 khóa TOEIC 600–800+.")
            ]
        ),

        new LevelSeed(
            TargetScore: 800,
            Difficulty: 3,
            SortOrder: 8,
            Title: "Chặng 3 • Listening Bẫy đề & Chữa đề Thực chiến (Part 1–7)",
            Description: "Học phần 3.3: 13 bài hóa giải bẫy Part 1–4, kiểm soát thời gian, chữa đề thực chiến Part 1–7 (Lesson 27) cùng bài Kiểm tra Giữa kỳ và Full Test 800+.",
            Lessons:
            [
                new(3, SkillType.Listening,
                    "Lesson 2: Listening Part 1 — Chủ đề Workplace",
                    "[TOEIC 800+] Lesson 2: Listening Part 1 — Chủ đề Workplace",
                    35, [new("Section 1: Part 1 Workplace (Phần A)"), new("Section 2: Part 1 Workplace (Phần B)")]),
                new(7, SkillType.Listening,
                    "Lesson 4: Listening Part 2 — Câu hỏi Who, Where và When",
                    "[TOEIC 800+] Lesson 4: Listening Part 2 — Câu hỏi Who, Where và When",
                    30, [new("Section 1: Part 2 Who, Where, When (L4)")]),
                new(11, SkillType.Listening,
                    "Lesson 6: Listening Part 3 — Kiểm soát thời gian",
                    "[TOEIC 800+] Lesson 6: Listening Part 3 — Kiểm soát thời gian",
                    35, [new("Section 1: Part 3 Kiểm soát thời gian (Phần A)"), new("Section 2: Part 3 Kiểm soát thời gian (Phần B)")]),
                new(15, SkillType.Listening,
                    "Lesson 8: Listening Part 4 — Office Talks",
                    "[TOEIC 800+] Lesson 8: Listening Part 4 — Office Talks",
                    35, [new("Section 1: Part 4 Office Talks (Phần A)"), new("Section 2: Part 4 Office Talks (Phần B)")]),
                new(17, SkillType.Listening,
                    "Lesson 9: Bẫy Part 1 & Câu hỏi Why của Part 2",
                    "[TOEIC 800+] Lesson 9: Bẫy Part 1 & Câu hỏi Why của Part 2",
                    35, [new("Section 1: Các bẫy Part 1 & Part 2 Why (Phần A)"), new("Section 2: Luyện tập bẫy Part 1 & 2 (Phần B)")]),
                new(23, SkillType.Listening,
                    "Lesson 12: Listening Part 3 — Câu hỏi về bảng biểu",
                    "[TOEIC 800+] Lesson 12: Listening Part 3 — Câu hỏi về bảng biểu",
                    35, [new("Section 1: Part 3 Câu hỏi bảng biểu (L12)")]),
                new(29, SkillType.Listening,
                    "Lesson 14: Listening Part 4 — Dạng câu hỏi chi tiết",
                    "[TOEIC 800+] Lesson 14: Listening Part 4 — Dạng câu hỏi chi tiết",
                    35, [new("Section 1: Part 4 Dạng câu hỏi chi tiết (L14)")]),
                new(33, SkillType.Listening,
                    "Lesson 16: Part 2 — 4 bẫy phổ biến của bài thi",
                    "[TOEIC 800+] Lesson 16: Part 2 — 4 bẫy phổ biến của bài thi",
                    35, [new("Section 1: 4 bẫy phổ biến Part 2 (L16)")]),
                new(35, SkillType.Listening,
                    "Lesson 17: Listening Part 3 — 3 bẫy phổ biến của bài thi",
                    "[TOEIC 800+] Lesson 17: Listening Part 3 — 3 bẫy phổ biến của bài thi",
                    35, [new("Section 1: 3 bẫy phổ biến Part 3 (L17)")]),
                new(39, SkillType.Listening,
                    "Lesson 19: Part 4 — Cách xử lý câu hỏi cuối cùng",
                    "[TOEIC 800+] Lesson 19: Part 4 — Cách xử lý câu hỏi cuối cùng",
                    35, [new("Section 1: Xử lý câu hỏi cuối bài nghe Part 4 (L19)")]),
                new(45, SkillType.Listening,
                    "Lesson 22: Listening Part 4 — Bẫy thông tin nhiễu",
                    "[TOEIC 800+] Lesson 22: Listening Part 4 — Bẫy thông tin nhiễu",
                    40, [new("Section 1: Part 4 Bẫy thông tin nhiễu (Video 1)"), new("Section 2: Part 4 Bẫy thông tin nhiễu (Video 2)")]),
                new(48, SkillType.Listening,
                    "Lesson 24: Ôn tập Listening tổng hợp",
                    "[TOEIC 800+] Lesson 24: Ôn tập Listening tổng hợp",
                    35, [new("Section 1: Tổng ôn Listening Part 1–4 (L24)")]),
                new(51, SkillType.General,
                    "Lesson 27: Chữa đề thực chiến Part 1–7",
                    "[TOEIC 800+] Lesson 27: Chữa đề thực chiến Part 1–7",
                    60, [
                    new("Section 1: Chữa đề Listening & Part 5 (Lesson 27)"),
                    new("Section 2: Chữa đề Reading Part 6"),
                    new("Section 3: Chữa đề Reading Part 7 (Phần A)"),
                    new("Section 4: Chữa đề Reading Part 7 (Phần B)")
                ])
            ],
            Tests:
            [
                new("Chặng 3 • Kiểm tra Giữa kỳ 600 - 800+ (Day 27)", TestType.MiniTest, 60, 720, "Kiểm tra giữa kỳ khóa TOEIC 600–800+."),
                new("Chặng 3 • Kiểm tra Cuối khóa 600 - 800+ (Day 50)", TestType.LevelCheckpoint, 120, 800, "Full Test kiểm tra cuối khóa TOEIC 800+.")
            ]
        )
    ];
}
