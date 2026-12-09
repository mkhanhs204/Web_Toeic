using FluentStep.DAL.Models;
using FluentStep.Shared.Constants;
using FluentStep.Shared.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FluentStep.DAL.Data;

public class SendData
{
    private const string CanonicalFirstModuleTitle = "Chặng 1 • Ngữ pháp Nền tảng (Ngữ pháp Plus)";

    private readonly FsaDbContext _context;
    private readonly ILogger<SendData> _logger;

    public SendData(FsaDbContext context, ILogger<SendData> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<DriveOutlineSeedResult> SeedDriveOutlineAsync(CancellationToken ct = default)
    {
        _logger.LogInformation("Đang khởi tạo đầu mục TOEIC PREP (Drive outline)...");
        var result = await ToeicDriveOutlineSeeder.SeedAsync(_context, ct);
        _logger.LogInformation(
            "Khởi tạo đầu mục hoàn tất: +{Levels} Levels, +{Lessons} Lessons, +{Sections} Sections, +{Tests} Tests (Cleaned {Cleaned}).",
            result.LevelsCreated, result.LessonsCreated, result.SectionsCreated, result.TestsCreated, result.LegacyItemsCleaned);
        return result;
    }

    public async Task<bool> SeedSampleSectionsAsync()
    {
        _logger.LogInformation("Kiểm tra dữ liệu nền TOEIC Prep...");

        if (!await _context.Database.CanConnectAsync())
            throw new InvalidOperationException("Không thể kết nối database.");

        bool changed = false;

        // 1. Ensure default Users exist
        User? studentOne = await _context.Users.IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => u.Email == "student1@example.com");

        if (!await _context.Users.IgnoreQueryFilters().AnyAsync())
        {
            var users = new List<User>
            {
                new()
                {
                    FullName = "Admin User",
                    Email = "admin@example.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                    AuthProvider = "Local",
                    Role = Roles.Admin
                },
                new()
                {
                    FullName = "Student One",
                    Email = "student1@example.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("student1"),
                    AuthProvider = "Local",
                    Role = Roles.Student,
                    TargetScore = 800
                },
                new()
                {
                    FullName = "Student Two",
                    Email = "student2@example.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("student2"),
                    AuthProvider = "Local",
                    Role = Roles.Student,
                    TargetScore = 650
                },
                new()
                {
                    FullName = "Student Three",
                    Email = "student3@example.com",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("student3"),
                    AuthProvider = "Local",
                    Role = Roles.Student,
                    TargetScore = 750
                }
            };

            await _context.Users.AddRangeAsync(users);
            await _context.SaveChangesAsync();
            studentOne = users[1];
            changed = true;
        }

        // 2. Skip outline seed if 8-module structure already initialized
        bool hasModularOutline = await _context.Levels
            .IgnoreQueryFilters()
            .AnyAsync(l => l.Title == CanonicalFirstModuleTitle);

        if (hasModularOutline)
        {
            int backfilled = await ToeicDriveOutlineSeeder.BackfillMissingVideoUrlsAsync(_context);
            if (backfilled > 0)
            {
                _logger.LogInformation("Đã đồng bộ thêm {Count} VideoUrl mặc định vào các section còn trống.", backfilled);
                changed = true;
            }
            else
            {
                _logger.LogInformation("Database đã có cấu trúc 8 học phần TOEIC Prep -> bỏ qua seed.");
            }
            return changed;
        }

        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            // 3. Auto-seed 3 Stages x 8 Modules, 91 Lessons, 162 Section slots, 15 Tests
            //    (Also safely migrates & cleans up legacy monolithic levels/lessons if any)
            var outlineResult = await ToeicDriveOutlineSeeder.SeedAsync(_context);

            var module11 = await _context.Levels
                .FirstOrDefaultAsync(l => l.CourseId == outlineResult.CourseId && l.Title == CanonicalFirstModuleTitle);

            if (studentOne is not null && module11 is not null)
            {
                bool alreadyUnlocked = await _context.UserLevels
                    .AnyAsync(ul => ul.UserId == studentOne.Id && ul.LevelId == module11.Id);
                if (!alreadyUnlocked)
                {
                    await _context.UserLevels.AddAsync(new UserLevel
                    {
                        UserId = studentOne.Id,
                        LevelId = module11.Id,
                        Status = LevelProgressStatus.InProgress,
                        UnlockedAt = DateTime.UtcNow
                    });
                }
            }

            // 4. Seed sample Flashcard vocabularies onto real modular lessons (if none yet)
            if (!await _context.LessonVocabularies.IgnoreQueryFilters().AnyAsync())
            {
                var nounLesson = await _context.Lessons
                    .FirstOrDefaultAsync(l => l.Title.Contains("Danh từ (Nouns)"));
                var businessLesson = await _context.Lessons
                    .FirstOrDefaultAsync(l => l.Title.Contains("Hợp đồng và Tiếp thị"));

                var vocabularies = new List<LessonVocabulary>();
                if (nounLesson is not null)
                {
                    vocabularies.AddRange(
                    [
                        new() { LessonId = nounLesson.Id, Word = "equipment", Phonetic = "/ɪˈkwɪpmənt/", PartOfSpeech = "n", MeaningVi = "thiết bị, trang bị (không đếm được)", ExampleSentence = "The office purchased new computer equipment.", SortOrder = 1 },
                        new() { LessonId = nounLesson.Id, Word = "merchandise", Phonetic = "/ˈmɜːrtʃəndaɪs/", PartOfSpeech = "n", MeaningVi = "hàng hóa (không đếm được)", ExampleSentence = "All damaged merchandise will be replaced free of charge.", SortOrder = 2 },
                        new() { LessonId = nounLesson.Id, Word = "representative", Phonetic = "/ˌreprɪˈzentətɪv/", PartOfSpeech = "n", MeaningVi = "người đại diện", ExampleSentence = "Please contact a customer service representative.", SortOrder = 3 }
                    ]);
                }
                if (businessLesson is not null)
                {
                    vocabularies.AddRange(
                    [
                        new() { LessonId = businessLesson.Id, Word = "agenda", Phonetic = "/əˈdʒendə/", PartOfSpeech = "n", MeaningVi = "chương trình nghị sự, lịch họp", ExampleSentence = "Let's review the items on today's agenda.", SortOrder = 1 },
                        new() { LessonId = businessLesson.Id, Word = "reimburse", Phonetic = "/ˌriːɪmˈbɜːrs/", PartOfSpeech = "v", MeaningVi = "hoàn trả chi phí", ExampleSentence = "The company will reimburse all travel expenses.", SortOrder = 2 }
                    ]);
                }
                if (vocabularies.Count > 0)
                {
                    await _context.LessonVocabularies.AddRangeAsync(vocabularies);
                }
            }

            // 5. Seed Sample interactive TOEIC Mini Test 01 (if no QuestionGroup exists yet)
            if (!await _context.QuestionGroups.IgnoreQueryFilters().AnyAsync() && module11 is not null)
            {
                var sampleMiniTest = new Test
                {
                    CourseId = outlineResult.CourseId,
                    LevelId = module11.Id,
                    LessonId = null,
                    Title = "TOEIC Mini Test 01 — Khởi động Chặng 1",
                    Description = "Đề kiểm tra mẫu tích hợp Listening (Part 1, 3) & Reading (Part 5, 7) kèm Transcript và giải thích chi tiết.",
                    ExamType = ExamType.Toeic,
                    TestType = TestType.MiniTest,
                    TimeLimitMinutes = 15,
                    TotalQuestions = 6,
                    PassScore = 400,
                    IsPublished = true,
                    QuestionGroups = new List<QuestionGroup>
                    {
                        new()
                        {
                            PartNumber = 1,
                            Skill = SkillType.Listening,
                            Title = "Part 1: Photographs",
                            Directions = "Look at the picture and listen to the four statements. Choose the statement that best describes what you see.",
                            AudioUrl = "https://www.soundhelix.com/examples/mp3/SoundHelix-Song-1.mp3",
                            ImageUrl = "https://placehold.co/600x400?text=TOEIC+Part+1+Office+Meeting",
                            Transcript = "(A) They are shaking hands across the table.\n(B) They are reviewing documents together in an office.\n(C) The conference room is completely empty.\n(D) A woman is cleaning the whiteboard.",
                            SortOrder = 1,
                            Questions = new List<Question>
                            {
                                new()
                                {
                                    QuestionNumber = 1,
                                    QuestionType = QuestionType.SingleChoice,
                                    QuestionText = "Listen and select the best description for the photograph.",
                                    Explanation = "Đáp án (B) mô tả đúng hành động mọi người đang cùng xem tài liệu trong văn phòng.",
                                    Answers = new List<Answer>
                                    {
                                        new() { OptionLabel = "A", AnswerText = "Statement (A)", IsCorrect = false },
                                        new() { OptionLabel = "B", AnswerText = "Statement (B)", IsCorrect = true },
                                        new() { OptionLabel = "C", AnswerText = "Statement (C)", IsCorrect = false },
                                        new() { OptionLabel = "D", AnswerText = "Statement (D)", IsCorrect = false }
                                    }
                                }
                            }
                        },
                        new()
                        {
                            PartNumber = 3,
                            Skill = SkillType.Listening,
                            Title = "Part 3: Short Conversation",
                            Directions = "Listen to a conversation between two colleagues and answer questions 2–3.",
                            AudioUrl = "https://www.soundhelix.com/examples/mp3/SoundHelix-Song-2.mp3",
                            Transcript = "M: Hi Linh, did you receive the updated budget report for the Q3 marketing campaign?\nW: Yes, I just reviewed it. We need to reduce printing costs by 10 percent before Friday's meeting.",
                            SortOrder = 2,
                            Questions = new List<Question>
                            {
                                new()
                                {
                                    QuestionNumber = 2,
                                    QuestionType = QuestionType.SingleChoice,
                                    QuestionText = "What document are the speakers discussing?",
                                    Explanation = "Người nam nhắc trực tiếp đến 'the updated budget report'.",
                                    Answers = new List<Answer>
                                    {
                                        new() { OptionLabel = "A", AnswerText = "A hiring schedule", IsCorrect = false },
                                        new() { OptionLabel = "B", AnswerText = "A budget report", IsCorrect = true },
                                        new() { OptionLabel = "C", AnswerText = "A travel itinerary", IsCorrect = false },
                                        new() { OptionLabel = "D", AnswerText = "A software manual", IsCorrect = false }
                                    }
                                },
                                new()
                                {
                                    QuestionNumber = 3,
                                    QuestionType = QuestionType.SingleChoice,
                                    QuestionText = "What does the woman suggest doing before Friday?",
                                    Explanation = "Người nữ nói 'reduce printing costs by 10 percent' (cắt giảm chi phí in ấn).",
                                    Answers = new List<Answer>
                                    {
                                        new() { OptionLabel = "A", AnswerText = "Hiring a new designer", IsCorrect = false },
                                        new() { OptionLabel = "B", AnswerText = "Postponing the campaign", IsCorrect = false },
                                        new() { OptionLabel = "C", AnswerText = "Cutting printing expenses", IsCorrect = true },
                                        new() { OptionLabel = "D", AnswerText = "Ordering new printers", IsCorrect = false }
                                    }
                                }
                            }
                        },
                        new()
                        {
                            PartNumber = 5,
                            Skill = SkillType.Reading,
                            Title = "Part 5: Incomplete Sentences",
                            Directions = "Choose the word or phrase that best completes each sentence.",
                            SortOrder = 3,
                            Questions = new List<Question>
                            {
                                new()
                                {
                                    QuestionNumber = 4,
                                    QuestionType = QuestionType.SingleChoice,
                                    QuestionText = "Ms. Tran has been asked to ------- the new interns during their first week at the company.",
                                    Explanation = "Sau 'to' cần động từ nguyên mẫu 'supervise' (giám sát, hướng dẫn).",
                                    Answers = new List<Answer>
                                    {
                                        new() { OptionLabel = "A", AnswerText = "supervise", IsCorrect = true },
                                        new() { OptionLabel = "B", AnswerText = "supervisor", IsCorrect = false },
                                        new() { OptionLabel = "C", AnswerText = "supervision", IsCorrect = false },
                                        new() { OptionLabel = "D", AnswerText = "supervising", IsCorrect = false }
                                    }
                                }
                            }
                        },
                        new()
                        {
                            PartNumber = 7,
                            Skill = SkillType.Reading,
                            Title = "Part 7: Reading Comprehension (Email Notice)",
                            Directions = "Read the notice and answer questions 5–6.",
                            PassageContent = "<p><strong>To:</strong> All Staff<br/><strong>From:</strong> Facilities Management<br/><strong>Subject:</strong> Elevator Maintenance</p><p>Please be advised that Elevator B will undergo routine maintenance this Saturday from 8:00 A.M. to 2:00 P.M. During this time, employees working on the fourth floor should use Elevator A or the east stairwell. Normal service will resume at 2:30 P.M.</p>",
                            SortOrder = 4,
                            Questions = new List<Question>
                            {
                                new()
                                {
                                    QuestionNumber = 5,
                                    QuestionType = QuestionType.SingleChoice,
                                    QuestionText = "What is the purpose of the notice?",
                                    Explanation = "Thông báo cho nhân viên biết việc bảo trì thang máy B vào thứ Bảy.",
                                    Answers = new List<Answer>
                                    {
                                        new() { OptionLabel = "A", AnswerText = "To announce a staff meeting", IsCorrect = false },
                                        new() { OptionLabel = "B", AnswerText = "To inform employees about elevator maintenance", IsCorrect = true },
                                        new() { OptionLabel = "C", AnswerText = "To request office renovations", IsCorrect = false },
                                        new() { OptionLabel = "D", AnswerText = "To introduce a new security policy", IsCorrect = false }
                                    }
                                },
                                new()
                                {
                                    QuestionNumber = 6,
                                    QuestionType = QuestionType.SingleChoice,
                                    QuestionText = "When will Elevator B return to normal operation?",
                                    Explanation = "Đoạn cuối ghi rõ 'Normal service will resume at 2:30 P.M.'",
                                    Answers = new List<Answer>
                                    {
                                        new() { OptionLabel = "A", AnswerText = "At 8:00 A.M.", IsCorrect = false },
                                        new() { OptionLabel = "B", AnswerText = "At 2:00 P.M.", IsCorrect = false },
                                        new() { OptionLabel = "C", AnswerText = "At 2:30 P.M.", IsCorrect = true },
                                        new() { OptionLabel = "D", AnswerText = "On Monday morning", IsCorrect = false }
                                    }
                                }
                            }
                        }
                    }
                };
                await _context.Tests.AddAsync(sampleMiniTest);
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            _logger.LogInformation("Seed database 8 học phần TOEIC Prep thành công!");
            return true;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "Seed thất bại, rollback toàn bộ.");
            throw;
        }
    }
}
