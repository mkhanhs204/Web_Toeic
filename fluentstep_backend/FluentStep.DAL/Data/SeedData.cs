using FluentStep.DAL.Models;
using FluentStep.Shared.Constants;
using FluentStep.Shared.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FluentStep.DAL.Data;

public class SendData
{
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
            "Khởi tạo đầu mục hoàn tất: +{Levels} Levels, +{Lessons} Lessons, +{Sections} Sections, +{Tests} Tests.",
            result.LevelsCreated, result.LessonsCreated, result.SectionsCreated, result.TestsCreated);
        return result;
    }

    public async Task SeedSampleSectionsAsync()
    {
        _logger.LogInformation("Kiểm tra dữ liệu mẫu TOEIC Prep...");

        if (!await _context.Database.CanConnectAsync())
            throw new InvalidOperationException("Không thể kết nối database.");

        if (await _context.Courses.IgnoreQueryFilters().AnyAsync())
        {
            _logger.LogInformation("Database đã có dữ liệu khóa học -> bỏ qua seed.");
            return;
        }

        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            // 1. Seed Users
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
            }

            // 2. Seed Course TOEIC
            var course = new Course
            {
                Title = "Khóa học TOEIC Listening & Reading (0 → 800+)",
                Slug = "toeic-lr-800",
                Description = "Lộ trình học và luyện thi TOEIC 7 Part theo chặng từ nền tảng đến chuyên sâu.",
                ThumbnailUrl = "toeic.png",
                ExamType = ExamType.Toeic,
                IsPublished = true
            };
            await _context.Courses.AddAsync(course);
            await _context.SaveChangesAsync();

            // 3. Seed 3 Levels (Chặng học kiểu Prep)
            var levels = new List<Level>
            {
                new()
                {
                    CourseId = course.Id,
                    Title = "Chặng 1: Nền tảng TOEIC (0 - 300+)",
                    Description = "Xây dựng gốc ngữ pháp, từ loại và phát âm cơ bản.",
                    Difficulty = 1,
                    TargetScore = 300,
                    SortOrder = 1,
                    IsActive = true
                },
                new()
                {
                    CourseId = course.Id,
                    Title = "Chặng 2: Trung cấp TOEIC (300 - 600+)",
                    Description = "Chiến thuật làm bài Part 1–5 và luyện từ vựng chủ đề công sở.",
                    Difficulty = 2,
                    TargetScore = 600,
                    SortOrder = 2,
                    IsActive = true
                },
                new()
                {
                    CourseId = course.Id,
                    Title = "Chặng 3: Chuyên sâu TOEIC (600 - 800+)",
                    Description = "Luyện nghe Part 3–4 tốc độ chuẩn và đọc hiểu Part 6–7 bẫy nâng cao.",
                    Difficulty = 3,
                    TargetScore = 800,
                    SortOrder = 3,
                    IsActive = true
                }
            };
            await _context.Levels.AddRangeAsync(levels);
            await _context.SaveChangesAsync();

            if (studentOne is not null)
            {
                await _context.UserLevels.AddAsync(new UserLevel
                {
                    UserId = studentOne.Id,
                    LevelId = levels[0].Id,
                    Status = LevelProgressStatus.InProgress,
                    UnlockedAt = DateTime.UtcNow
                });
            }

            // 4. Seed Lessons
            var level1Lessons = new List<Lesson>
            {
                new() { LevelId = levels[0].Id, DayNumber = 1, Skill = SkillType.Grammar, Title = "Lesson 1: Giới thiệu lộ trình & Cấu trúc câu", EstimatedMinutes = 25, SortOrder = 1 },
                new() { LevelId = levels[0].Id, DayNumber = 2, Skill = SkillType.Grammar, Title = "Lesson 2: Danh từ (Nouns)", EstimatedMinutes = 35, SortOrder = 2 },
                new() { LevelId = levels[0].Id, DayNumber = 3, Skill = SkillType.Grammar, Title = "Lesson 3: Động từ & Các thì cơ bản", EstimatedMinutes = 40, SortOrder = 3 },
                new() { LevelId = levels[0].Id, DayNumber = 4, Skill = SkillType.Grammar, Title = "Lesson 4: Đại từ (Pronouns)", EstimatedMinutes = 30, SortOrder = 4 },
                new() { LevelId = levels[0].Id, DayNumber = 5, Skill = SkillType.Grammar, Title = "Lesson 5: Tính từ và Trạng từ", EstimatedMinutes = 35, SortOrder = 5 },
                new() { LevelId = levels[0].Id, DayNumber = 6, Skill = SkillType.Grammar, Title = "Lesson 6: Giới từ (Prepositions)", EstimatedMinutes = 25, SortOrder = 6 },
                new() { LevelId = levels[0].Id, DayNumber = 7, Skill = SkillType.Grammar, Title = "Lesson 7: Bổ ngữ & Các mẫu câu TOEIC", EstimatedMinutes = 35, SortOrder = 7 }
            };

            var level2Lessons = new List<Lesson>
            {
                new() { LevelId = levels[1].Id, DayNumber = 8, Skill = SkillType.Listening, Title = "Lesson 8: Chiến thuật Part 1 — Mô tả tranh", EstimatedMinutes = 30, SortOrder = 1 },
                new() { LevelId = levels[1].Id, DayNumber = 9, Skill = SkillType.Listening, Title = "Lesson 9: Chiến thuật Part 2 — Hỏi & Đáp", EstimatedMinutes = 35, SortOrder = 2 },
                new() { LevelId = levels[1].Id, DayNumber = 10, Skill = SkillType.Reading, Title = "Lesson 10: Part 5 — Bẫy Từ loại & Chia thì", EstimatedMinutes = 35, SortOrder = 3 },
                new() { LevelId = levels[1].Id, DayNumber = 11, Skill = SkillType.Vocabulary, Title = "Lesson 11: Từ vựng TOEIC chủ đề Văn phòng & Nhân sự", EstimatedMinutes = 30, SortOrder = 4 }
            };

            var level3Lessons = new List<Lesson>
            {
                new() { LevelId = levels[2].Id, DayNumber = 12, Skill = SkillType.Listening, Title = "Lesson 12: Part 3 & 4 — Paraphrase và Câu hỏi biểu đồ", EstimatedMinutes = 45, SortOrder = 1 },
                new() { LevelId = levels[2].Id, DayNumber = 13, Skill = SkillType.Reading, Title = "Lesson 13: Part 6 — Điền câu vào đoạn văn", EstimatedMinutes = 35, SortOrder = 2 },
                new() { LevelId = levels[2].Id, DayNumber = 14, Skill = SkillType.Reading, Title = "Lesson 14: Part 7 — Đọc hiểu đoạn đơn & Đa đoạn", EstimatedMinutes = 50, SortOrder = 3 },
                new() { LevelId = levels[2].Id, DayNumber = 15, Skill = SkillType.General, Title = "Lesson 15: Chiến thuật phân bổ 120 phút phòng thi thật", EstimatedMinutes = 30, SortOrder = 4 }
            };

            var allLessons = level1Lessons.Concat(level2Lessons).Concat(level3Lessons).ToList();
            await _context.Lessons.AddRangeAsync(allLessons);
            await _context.SaveChangesAsync();

            // 5. Seed Sections (giữ lại video Cloudinary thực tế cho Chặng 1)
            var sections = new List<Section>
            {
                new() { LessonId = level1Lessons[0].Id, SectionType = SectionType.Video, Title = "1.1 Giới thiệu khóa học", VideoUrl = "https://res.cloudinary.com/diuljhc03/video/upload/v1764686592/L1S1_final.mp4_c6cxrx.mp4", TheoryContent = "<h3>Chào mừng đến với lộ trình TOEIC!</h3><p>Tổng quan cấu trúc đề thi TOEIC 200 câu (Listening 100 + Reading 100) và mục tiêu từng chặng.</p>", SortOrder = 1, DurationSeconds = 600 },
                new() { LessonId = level1Lessons[0].Id, SectionType = SectionType.Video, Title = "1.2 Cấu trúc cơ bản của câu trong Tiếng Anh", VideoUrl = "https://res.cloudinary.com/diuljhc03/video/upload/v1764686595/L1S2_final.mp4_jmlfy5.mp4", TheoryContent = "<p>Nắm vững S + V + O làm nền tảng giải nhanh Part 5.</p>", SortOrder = 2, DurationSeconds = 900 },

                new() { LessonId = level1Lessons[1].Id, SectionType = SectionType.Video, Title = "2.1 Các loại danh từ", VideoUrl = "https://res.cloudinary.com/diuljhc03/video/upload/v1764701095/1._C%C3%81C_LO%E1%BA%A0I_DANH_T%E1%BB%AA.mp4_emql9o.mp4", TheoryContent = "<p>Phân biệt danh từ chung, danh từ riêng, danh từ trừu tượng thường gặp trong TOEIC.</p>", SortOrder = 1, DurationSeconds = 900 },
                new() { LessonId = level1Lessons[1].Id, SectionType = SectionType.Video, Title = "2.2 Danh từ đếm được và không đếm được", VideoUrl = "https://res.cloudinary.com/diuljhc03/video/upload/v1764686663/2.mp4_5_xwsk8x.mp4", TheoryContent = "<p>Mẹo nhận diện danh từ không đếm được hay bẫy trong đề thi (information, equipment, furniture...).</p>", SortOrder = 2, DurationSeconds = 1200 },
                new() { LessonId = level1Lessons[1].Id, SectionType = SectionType.Video, Title = "2.3 Danh từ sở hữu cách", VideoUrl = "https://res.cloudinary.com/diuljhc03/video/upload/v1764686676/3.mp4_2_zcschc.mp4", TheoryContent = "<p>Cách dùng 's và s' trong cụm danh từ TOEIC.</p>", SortOrder = 3, DurationSeconds = 2000 },
                new() { LessonId = level1Lessons[1].Id, SectionType = SectionType.Video, Title = "2.4 Hạn định từ", VideoUrl = "https://res.cloudinary.com/diuljhc03/video/upload/v1764686717/4.mp4_ys34sv.mp4", TheoryContent = "<p>Cách dùng a/an/the, many/much, few/little đi kèm danh từ.</p>", SortOrder = 4, DurationSeconds = 2000 },

                new() { LessonId = level1Lessons[2].Id, SectionType = SectionType.Video, Title = "3.1 Các loại động từ", VideoUrl = "https://res.cloudinary.com/diuljhc03/video/upload/v1764700665/1.mp4_c1ouul.mp4", TheoryContent = "<p>Nội động từ, ngoại động từ và động từ nối.</p>", SortOrder = 1, DurationSeconds = 1100 },
                new() { LessonId = level1Lessons[2].Id, SectionType = SectionType.Video, Title = "3.2 Thì hiện tại đơn", VideoUrl = "https://res.cloudinary.com/diuljhc03/video/upload/v1764700660/2.mp4_5_bhwqeb.mp4", TheoryContent = "<p>Dấu hiệu nhận biết và quy tắc chia động từ hiện tại đơn.</p>", SortOrder = 2, DurationSeconds = 1300 },
                new() { LessonId = level1Lessons[2].Id, SectionType = SectionType.Video, Title = "3.3 Thì hiện tại tiếp diễn", VideoUrl = "https://res.cloudinary.com/diuljhc03/video/upload/v1764700658/4.mp4_qdbunr.mp4", TheoryContent = "<p>Dùng cho hành động đang diễn ra và kế hoạch tương lai gần.</p>", SortOrder = 3, DurationSeconds = 1400 },
                new() { LessonId = level1Lessons[2].Id, SectionType = SectionType.Video, Title = "3.4 Thì quá khứ đơn", VideoUrl = "https://res.cloudinary.com/diuljhc03/video/upload/v1764700658/5.mp4_t1ctal.mp4", TheoryContent = "<p>Cách chia V2/V-ed và bẫy mốc thời gian quá khứ.</p>", SortOrder = 4, DurationSeconds = 1400 },
                new() { LessonId = level1Lessons[2].Id, SectionType = SectionType.Video, Title = "3.5 Thì tương lai đơn và tương lai gần", VideoUrl = "https://res.cloudinary.com/diuljhc03/video/upload/v1764700661/6.mp4_itehpg.mp4", TheoryContent = "<p>Phân biệt will và be going to.</p>", SortOrder = 5, DurationSeconds = 1400 },
                new() { LessonId = level1Lessons[2].Id, SectionType = SectionType.Video, Title = "3.6 Danh động từ và động từ nguyên thể", VideoUrl = "https://res.cloudinary.com/diuljhc03/video/upload/v1764700608/7.mp4_3_xbf7lm.mp4", TheoryContent = "<p>Các động từ đi kèm V-ing và to-V hay xuất hiện ở Part 5.</p>", SortOrder = 6, DurationSeconds = 2500 },

                new() { LessonId = level1Lessons[3].Id, SectionType = SectionType.Video, Title = "4.1 Tính từ sở hữu và đại từ sở hữu", VideoUrl = "https://res.cloudinary.com/diuljhc03/video/upload/v1764700834/2.mp4_5_lqf4a2.mp4", TheoryContent = "<p>Phân biệt my/mine, their/theirs.</p>", SortOrder = 1, DurationSeconds = 1500 },
                new() { LessonId = level1Lessons[3].Id, SectionType = SectionType.Video, Title = "4.2 Đại từ phản thân", VideoUrl = "https://res.cloudinary.com/diuljhc03/video/upload/v1764700835/3.mp4_we0swz.mp4", TheoryContent = "<p>Cách dùng myself, yourself, themselves làm tân ngữ hoặc nhấn mạnh.</p>", SortOrder = 2, DurationSeconds = 1600 },

                new() { LessonId = level1Lessons[4].Id, SectionType = SectionType.Video, Title = "5.1 Giới thiệu về Tính từ", VideoUrl = "https://res.cloudinary.com/diuljhc03/video/upload/v1764700887/1.mp4_zkyiq4.mp4", TheoryContent = "<p>Vị trí tính từ trước danh từ và sau động từ nối.</p>", SortOrder = 1, DurationSeconds = 1800 },
                new() { LessonId = level1Lessons[4].Id, SectionType = SectionType.Video, Title = "5.2 Các loại Tính từ và trật tự Tính từ", VideoUrl = "https://res.cloudinary.com/diuljhc03/video/upload/v1764700888/2.mp4_5_ckwwzz.mp4", TheoryContent = "<p>Phân biệt tính từ đuôi -ing và -ed.</p>", SortOrder = 2, DurationSeconds = 2000 },
                new() { LessonId = level1Lessons[4].Id, SectionType = SectionType.Video, Title = "5.3 Giới thiệu về Trạng Từ", VideoUrl = "https://res.cloudinary.com/diuljhc03/video/upload/v1764700884/3.mp4_2_wavx7u.mp4", TheoryContent = "<p>Cách thành lập trạng từ và chức năng bổ nghĩa.</p>", SortOrder = 3, DurationSeconds = 1900 },
                new() { LessonId = level1Lessons[4].Id, SectionType = SectionType.Video, Title = "5.4 Vị trí Trạng từ và Luyện tập", VideoUrl = "https://res.cloudinary.com/diuljhc03/video/upload/v1764700886/4.mp4_irtmtm.mp4", TheoryContent = "<p>Bài tập nhận diện nhanh vị trí trạng từ trong Part 5.</p>", SortOrder = 4, DurationSeconds = 2000 },
                new() { LessonId = level1Lessons[4].Id, SectionType = SectionType.Video, Title = "5.5 So sánh với tính từ và trạng từ", VideoUrl = "https://res.cloudinary.com/diuljhc03/video/upload/v1764700897/5.mp4_wwvwp7.mp4", TheoryContent = "<p>So sánh bằng, so sánh hơn và so sánh nhất.</p>", SortOrder = 5, DurationSeconds = 2000 },

                new() { LessonId = level1Lessons[5].Id, SectionType = SectionType.Video, Title = "6.1 Giới từ chỉ thời gian", VideoUrl = "https://res.cloudinary.com/diuljhc03/video/upload/v1764700968/2.mp4_5_wvhblo.mp4", TheoryContent = "<p>Phân biệt at, on, in, during, until, by trong bài thi TOEIC.</p>", SortOrder = 1, DurationSeconds = 1500 },

                new() { LessonId = level1Lessons[6].Id, SectionType = SectionType.Video, Title = "7.1 Bổ Ngữ", VideoUrl = "https://res.cloudinary.com/diuljhc03/video/upload/v1764701124/1.mp4_cvn9ju.mp4", TheoryContent = "<p>Bổ ngữ chủ ngữ và bổ ngữ tân ngữ.</p>", SortOrder = 1, DurationSeconds = 1600 },
                new() { LessonId = level1Lessons[6].Id, SectionType = SectionType.Video, Title = "7.2 Các loại câu trong tiếng Anh", VideoUrl = "https://res.cloudinary.com/diuljhc03/video/upload/v1764701183/2.mp4_5_e1zrf1.mp4", TheoryContent = "<p>Câu đơn, câu ghép và câu phức.</p>", SortOrder = 2, DurationSeconds = 2200 },
                new() { LessonId = level1Lessons[6].Id, SectionType = SectionType.Video, Title = "7.3 Cấu trúc There và chủ ngữ giả It", VideoUrl = "https://res.cloudinary.com/diuljhc03/video/upload/v1764701177/3.mp4_3_ivux9p.mp4", TheoryContent = "<p>Ứng dụng cấu trúc chủ ngữ giả It trong Part 5 & 6.</p>", SortOrder = 3, DurationSeconds = 1900 }
            };
            await _context.Sections.AddRangeAsync(sections);
            await _context.SaveChangesAsync();

            // 6. Seed LessonVocabularies (Từ vựng Flashcard mẫu kiểu Prep)
            var vocabularies = new List<LessonVocabulary>
            {
                new() { LessonId = level1Lessons[1].Id, Word = "equipment", Phonetic = "/ɪˈkwɪpmənt/", PartOfSpeech = "n", MeaningVi = "thiết bị, trang bị (không đếm được)", ExampleSentence = "The office purchased new computer equipment.", SortOrder = 1 },
                new() { LessonId = level1Lessons[1].Id, Word = "merchandise", Phonetic = "/ˈmɜːrtʃəndaɪs/", PartOfSpeech = "n", MeaningVi = "hàng hóa (không đếm được)", ExampleSentence = "All damaged merchandise will be replaced free of charge.", SortOrder = 2 },
                new() { LessonId = level1Lessons[1].Id, Word = "representative", Phonetic = "/ˌreprɪˈzentətɪv/", PartOfSpeech = "n", MeaningVi = "người đại diện", ExampleSentence = "Please contact a customer service representative.", SortOrder = 3 },
                new() { LessonId = level2Lessons[3].Id, Word = "agenda", Phonetic = "/əˈdʒendə/", PartOfSpeech = "n", MeaningVi = "chương trình nghị sự, lịch họp", ExampleSentence = "Let's review the items on today's agenda.", SortOrder = 1 },
                new() { LessonId = level2Lessons[3].Id, Word = "reimburse", Phonetic = "/ˌriːɪmˈbɜːrs/", PartOfSpeech = "v", MeaningVi = "hoàn trả chi phí", ExampleSentence = "The company will reimburse all travel expenses.", SortOrder = 2 }
            };
            await _context.LessonVocabularies.AddRangeAsync(vocabularies);
            await _context.SaveChangesAsync();

            // 7. Seed Sample TOEIC Mini Test (chuẩn QuestionGroup Part 1, 3, 5, 7)
            var sampleMiniTest = new Test
            {
                CourseId = course.Id,
                LevelId = levels[0].Id,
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
            await _context.SaveChangesAsync();

            await transaction.CommitAsync();
            _logger.LogInformation("Seed database TOEIC Prep thành công!");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "Seed thất bại, rollback toàn bộ.");
            throw;
        }
    }
}
