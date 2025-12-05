using FluentStep.DAL.Data;
using FluentStep.DAL.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FluentStep.DAL.Data
{
    public class SendData
    {
        private readonly FsaDbContext _context;
        private readonly ILogger<SendData> _logger;

        public SendData(FsaDbContext context, ILogger<SendData> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task SeedSampleSectionsAsync()
        {
            _logger.LogInformation("Bắt đầu seed dữ liệu mẫu...");

            if (!await _context.Database.CanConnectAsync())
                throw new InvalidOperationException("Không thể kết nối database.");

            // Nếu DB đã có dữ liệu thì bỏ qua
            if (await _context.Courses.AnyAsync())
            {
                _logger.LogWarning("Database đã có dữ liệu → bỏ qua seed.");
                return;
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // ===========================
                // 🟢 Seed Users
                // ===========================
                if (!await _context.Users.AnyAsync())
                {
                    var users = new List<User>
                    {
                        new User {
                            Full_Name = "Admin User",
                            Email = "admin@example.com",
                            Password_Hash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                            Role = "admin"
                        },
                        new User {
                            Full_Name = "Student One",
                            Email = "student1@example.com",
                            Password_Hash = BCrypt.Net.BCrypt.HashPassword("student1"),
                            Role = "student"
                        },
                        new User {
                            Full_Name = "Student Two",
                            Email = "student2@example.com",
                            Password_Hash = BCrypt.Net.BCrypt.HashPassword("student2"),
                            Role = "student"
                        },
                        new User {
                            Full_Name = "Student Three",
                            Email = "student3@example.com",
                            Password_Hash = BCrypt.Net.BCrypt.HashPassword("student3"),
                            Role = "student"
                        }
                    };

                    _context.Users.AddRange(users);
                    await _context.SaveChangesAsync();
                }

                // Tạo Course
                _logger.LogInformation("Đang tạo Course...");
                var course = new Course
                {
                    Title = "Khóa học Toeic",
                    Description = "Khóa học rèn luyện, hướng dẫn ôn tập và luyện thi Toeic",
                    Thumbnail = "toeic.png",
                    Created_At = DateTime.Now
                };
                _context.Courses.Add(course);
                await _context.SaveChangesAsync();

                // Tạo 3 Levels
                _logger.LogInformation("Đang tạo 3 Levels...");
                var levels = new List<Level>
                {
                    new Level
                    {
                        Course_Id = course.Id,
                        Title = "Level 1: Nền tảng Toeic 0 - 300+",
                        Description = "Học các kiến thức nền tảng ngữ pháp và từ vựng cơ bản",
                        Difficulty = 1,
                        Price = 100,
                        Sort_Order = 1,
                        Is_Active = true
                    },
                    new Level
                    {
                        Course_Id = course.Id,
                        Title = "Level 2: Trung cấp Toeic 300 - 600+ ",
                        Description = "Khoá học về từ vựng Trung Cấp và Toeic 600+",
                        Difficulty = 2,
                        Price = 200,
                        Sort_Order = 2,
                        Is_Active = true
                    },
                    new Level
                    {
                        Course_Id = course.Id,
                        Title = "Level 3: Chuyên Sâu Toeic 800+",
                        Description = "Khoá học về từ vựng Chuyên Sâu và Toeic 800+",
                        Difficulty = 3,
                        Price = 300,
                        Sort_Order = 3,
                        Is_Active = true
                    }
                };
                _context.Levels.AddRange(levels);
                await _context.SaveChangesAsync();

                // Tạo Lessons cho Level 1
                var level1Lessons = new List<Lesson>
                {
                    new Lesson { Level_Id = levels[0].Id, Title = "Lesson 1: INTRODUCTION", Sort_Order = 1 },
                    new Lesson { Level_Id = levels[0].Id, Title = "Lesson 2: Danh từ", Sort_Order = 2 },
                    new Lesson { Level_Id = levels[0].Id, Title = "Lesson 3: Động từ", Sort_Order = 3 },
                    new Lesson { Level_Id = levels[0].Id, Title = "Lesson 4: Đại từ", Sort_Order = 4 },
                    new Lesson { Level_Id = levels[0].Id, Title = "Lesson 5: Tính từ và trạng từ", Sort_Order = 5 },
                    new Lesson { Level_Id = levels[0].Id, Title = "Lesson 6: Giới từ", Sort_Order = 6 },
                    new Lesson { Level_Id = levels[0].Id, Title = "Lesson 7: Các mẫu câu", Sort_Order = 7 }
                };
                // Tạo Lessons cho Level 2
                var level2Lessons = new List<Lesson>
                {
                    new Lesson { Level_Id = levels[1].Id, Title = "Bài 5: Angular Framework", Sort_Order = 1 },
                    new Lesson { Level_Id = levels[1].Id, Title = "Bài 6: RESTful API", Sort_Order = 2 },
                    new Lesson { Level_Id = levels[1].Id, Title = "Bài 7: Database và SQL", Sort_Order = 3 },
                    new Lesson { Level_Id = levels[1].Id, Title = "Bài 8: Authentication & Authorization", Sort_Order = 4 }
                };
                // Tạo Lessons cho Level 3
                var level3Lessons = new List<Lesson>
                {
                    new Lesson { Level_Id = levels[2].Id, Title = "Bài 9: Advanced Angular Patterns", Sort_Order = 1 },
                    new Lesson { Level_Id = levels[2].Id, Title = "Bài 10: Performance Optimization", Sort_Order = 2 },
                    new Lesson { Level_Id = levels[2].Id, Title = "Bài 11: Deployment và CI/CD", Sort_Order = 3 },
                    new Lesson { Level_Id = levels[2].Id, Title = "Bài 12: Security Best Practices", Sort_Order = 4 }
                };

                var allLessons = level1Lessons.Concat(level2Lessons).Concat(level3Lessons).ToList();
                _context.Lessons.AddRange(allLessons);
                await _context.SaveChangesAsync();

                // Tạo Sections cho từng Lesson
                var allSections = new List<Section>();

                // Sections cho Lesson 1 (Level 1)
                allSections.AddRange(new[]
            {
                new Section
                {
                    Lesson_Id = level1Lessons[0].Id,
                    Title = "1.1 Giới thiệu khóa học",
                    Video_Url = "https://res.cloudinary.com/diuljhc03/video/upload/v1764686592/L1S1_final.mp4_c6cxrx.mp4",
                    Theory_Content = "<h3>Chào mừng đến với khóa học!</h3><p>Trong bài học này, chúng ta sẽ tìm hiểu tổng quan về lập trình web, các công nghệ cần thiết và lộ trình học tập.</p><ul><li>Tổng quan về Web Development</li><li>Các công nghệ Frontend và Backend</li><li>Môi trường phát triển</li></ul>",
                    Sort_Order = 1,
                    Duration = 600
                },
                new Section
                {
                    Lesson_Id = level1Lessons[0].Id,
                    Title = "1.2 Giới thiệu về cấu trúc cơ bản của câu trong Tiếng Anh",
                    Video_Url = "https://res.cloudinary.com/diuljhc03/video/upload/v1764686595/L1S2_final.mp4_jmlfy5.mp4",
                    Theory_Content = "<h3>Coming soon</h3><p>Sắp ra mắt</p>",
                    Sort_Order = 2,
                    Duration = 900
                },
            });

                // Sections cho Lesson 2 (Level 1) - HTML
                allSections.AddRange(new[]
            {
                new Section
                {
                    Lesson_Id = level1Lessons[1].Id,
                    Title = "2.1 Các loại danh từ",
                    Video_Url = "https://res.cloudinary.com/diuljhc03/video/upload/v1764701095/1._C%C3%81C_LO%E1%BA%A0I_DANH_T%E1%BB%AA.mp4_emql9o.mp4",
                    Theory_Content = "<h3>HTML là gì?</h3><p>HTML (HyperText Markup Language) là ngôn ngữ đánh dấu để tạo cấu trúc cho trang web. Học về các thẻ HTML cơ bản như &lt;html&gt;, &lt;head&gt;, &lt;body&gt;, &lt;div&gt;, &lt;p&gt;, &lt;h1&gt;-&lt;h6&gt;.</p>",
                    Sort_Order = 1,
                    Duration = 900
                },
                new Section
                {
                    Lesson_Id = level1Lessons[1].Id,
                    Title = "2.2 Phân biệt danh từ đếm được và không đếm được",
                    Video_Url = "https://res.cloudinary.com/diuljhc03/video/upload/v1764686663/2.mp4_5_xwsk8x.mp4",
                    Theory_Content = "<h3>Xử lý Form</h3><p>Học cách tạo form, các loại input, validation và submit form.</p>",
                    Sort_Order = 2,
                    Duration = 1200
                },
                new Section
                {
                    Lesson_Id = level1Lessons[1].Id,
                    Title = "2.3 Danh từ sở hữu cách",
                    Video_Url = "https://res.cloudinary.com/diuljhc03/video/upload/v1764686676/3.mp4_2_zcschc.mp4",
                    Theory_Content = "<h3>HTML có ý nghĩa</h3><p>Sử dụng các thẻ semantic như &lt;header&gt;, &lt;nav&gt;, &lt;main&gt;, &lt;section&gt;, &lt;article&gt;, &lt;footer&gt; để tạo cấu trúc rõ ràng.</p>",
                    Sort_Order = 3,
                    Duration = 2000
                },
                new Section
                {
                    Lesson_Id = level1Lessons[1].Id,
                    Title = "2.4 Hạn định từ",
                    Video_Url = "https://res.cloudinary.com/diuljhc03/video/upload/v1764686717/4.mp4_ys34sv.mp4",
                    Theory_Content = "<h3>HTML có ý nghĩa</h3><p>Sử dụng các thẻ semantic như &lt;header&gt;, &lt;nav&gt;, &lt;main&gt;, &lt;section&gt;, &lt;article&gt;, &lt;footer&gt; để tạo cấu trúc rõ ràng.</p>",
                    Sort_Order = 4,
                    Duration = 2000
                }
            });

                
                allSections.AddRange(new[]
            {
                new Section
                {
                    Lesson_Id = level1Lessons[2].Id,
                    Title = "3.1 Các loại động từ",
                    Video_Url = "https://res.cloudinary.com/diuljhc03/video/upload/v1764700665/1.mp4_c1ouul.mp4",
                    Theory_Content = "<h3>CSS cơ bản</h3><p>Học về CSS selectors, properties, values, và cách áp dụng style cho HTML elements.</p>",
                    Sort_Order = 1,
                    Duration = 1100
                },
                new Section
                {
                    Lesson_Id = level1Lessons[2].Id,
                    Title = "3.2 Thì hiện tại đơn",
                    Video_Url = "https://res.cloudinary.com/diuljhc03/video/upload/v1764700660/2.mp4_5_bhwqeb.mp4",
                    Theory_Content = "<h3>Flexbox Layout</h3><p>Học cách sử dụng Flexbox để tạo layout responsive và linh hoạt.</p>",
                    Sort_Order = 2,
                    Duration = 1300
                },
                new Section
                {
                    Lesson_Id = level1Lessons[2].Id,
                    Title = "3.3 Thì hiện tại tiếp diễn",
                    Video_Url = "https://res.cloudinary.com/diuljhc03/video/upload/v1764700658/4.mp4_qdbunr.mp4",
                    Theory_Content = "<h3>CSS Grid</h3><p>Học về CSS Grid để tạo layout phức tạp và chuyên nghiệp.</p>",
                    Sort_Order = 3,
                    Duration = 1400
                },
                new Section
                {
                    Lesson_Id = level1Lessons[2].Id,
                    Title = "3.4 Thì quá khứ đơn",
                    Video_Url = "https://res.cloudinary.com/diuljhc03/video/upload/v1764700658/5.mp4_t1ctal.mp4",
                    Theory_Content = "<h3>CSS Grid</h3><p>Học về CSS Grid để tạo layout phức tạp và chuyên nghiệp.</p>",
                    Sort_Order = 4,
                    Duration = 1400
                },
                new Section
                {
                    Lesson_Id = level1Lessons[2].Id,
                    Title = "3.5 Thì tương lai đơn và tương lai gần",
                    Video_Url = "https://res.cloudinary.com/diuljhc03/video/upload/v1764700661/6.mp4_itehpg.mp4",
                    Theory_Content = "<h3>CSS Grid</h3><p>Học về CSS Grid để tạo layout phức tạp và chuyên nghiệp.</p>",
                    Sort_Order = 5,
                    Duration = 1400
                },
                new Section
                {
                    Lesson_Id = level1Lessons[2].Id,
                    Title = "3.6 Danh động từ và động từ nguyên thể",
                    Video_Url = "https://res.cloudinary.com/diuljhc03/video/upload/v1764700608/7.mp4_3_xbf7lm.mp4",
                    Theory_Content = "<h3> Coming soon</h3>",
                    Sort_Order = 6,
                    Duration = 2500
                }
            });

                // Sections cho Lesson 4 (Level 1) - JavaScript
                allSections.AddRange(new[]
            {
                new Section
                {
                    Lesson_Id = level1Lessons[3].Id,
                    Title = "4.1 Tính từ sở hữu và đại từ sở hữu ",
                    Video_Url = "https://res.cloudinary.com/diuljhc03/video/upload/v1764700834/2.mp4_5_lqf4a2.mp4",
                    Theory_Content = "<h3>Giới thiệu JavaScript</h3><p>Học về biến, kiểu dữ liệu, toán tử, và cấu trúc điều khiển trong JavaScript.</p>",
                    Sort_Order = 1,
                    Duration = 1500
                },
                new Section
                {
                    Lesson_Id = level1Lessons[3].Id,
                    Title = "4.2 Đại từ phản thân",
                    Video_Url = "https://res.cloudinary.com/diuljhc03/video/upload/v1764700835/3.mp4_we0swz.mp4",
                    Theory_Content = "<h3>Functions và Objects</h3><p>Học cách tạo và sử dụng functions, objects, arrays trong JavaScript.</p>",
                    Sort_Order = 2,
                    Duration = 1600
                }
            });

                // Sections cho Lesson 5 (Level 1)
                allSections.AddRange(new[]
            {
                new Section
                {
                    Lesson_Id = level1Lessons[4].Id,
                    Title = "5.1 Giới thiệu về Tính từ",
                    Video_Url = "https://res.cloudinary.com/diuljhc03/video/upload/v1764700887/1.mp4_zkyiq4.mp4",
                    Theory_Content = "<h3>Angular Framework</h3><p>Tìm hiểu về Angular, kiến trúc, components, modules, và cách setup project Angular.</p>",
                    Sort_Order = 1,
                    Duration = 1800
                },
                new Section
                {
                    Lesson_Id = level1Lessons[4].Id,
                    Title = "5.2 Các loại Tính từ và trật tự Tính từ",
                    Video_Url = "https://res.cloudinary.com/diuljhc03/video/upload/v1764700888/2.mp4_5_ckwwzz.mp4",
                    Theory_Content = "<h3>Components</h3><p>Học cách tạo components, sử dụng templates, data binding, và directives.</p>",
                    Sort_Order = 2,
                    Duration = 2000
                },
                new Section
                {
                    Lesson_Id = level1Lessons[4].Id,
                    Title = "5.3 Giới thiệu về Trạng Từ",
                    Video_Url = "https://res.cloudinary.com/diuljhc03/video/upload/v1764700884/3.mp4_2_wavx7u.mp4",
                    Theory_Content = "<h3>Services</h3><p>Học về services, dependency injection, và cách tổ chức code trong Angular.</p>",
                    Sort_Order = 3,
                    Duration = 1900
                },
                new Section
                {
                    Lesson_Id = level1Lessons[4].Id,
                    Title = "5.4 Vị trí Trạng từ và Luyện tập",
                    Video_Url = "https://res.cloudinary.com/diuljhc03/video/upload/v1764700886/4.mp4_irtmtm.mp4",
                    Theory_Content = "<h3>Coming soon</h3>",
                    Sort_Order = 4,
                    Duration = 2000
                },
                new Section
                {
                    Lesson_Id = level1Lessons[4].Id,
                    Title = "5.5 So sánh với tính từ và trạng từ",
                    Video_Url = "https://res.cloudinary.com/diuljhc03/video/upload/v1764700897/5.mp4_wwvwp7.mp4",
                    Theory_Content = "<h3>Coming soon</h3>",
                    Sort_Order = 5,
                    Duration = 2000
                }
            });

                
                allSections.AddRange(new[]
            {
                new Section
                {
                    Lesson_Id = level1Lessons[5].Id,
                    Title = "6.1 Giới từ chỉ thời gian",
                    Video_Url = "https://res.cloudinary.com/diuljhc03/video/upload/v1764700968/2.mp4_5_wvhblo.mp4",
                    Theory_Content = "<h3>REST API là gì?</h3><p>Tìm hiểu về RESTful API, HTTP methods (GET, POST, PUT, DELETE), và cách thiết kế API.</p>",
                    Sort_Order = 1,
                    Duration = 1500
                }
            });

                // Sections cho Lesson 7 (Level 1) - Database
                allSections.AddRange(new[]
            {
                new Section
                {
                    Lesson_Id = level1Lessons[6].Id,
                    Title = "7.1 Bổ Ngữ",
                    Video_Url = "https://res.cloudinary.com/diuljhc03/video/upload/v1764701124/1.mp4_cvn9ju.mp4",
                    Theory_Content = "<h3>Database cơ bản</h3><p>Tìm hiểu về database, SQL Server, tables, relationships, và normalization.</p>",
                    Sort_Order = 1,
                    Duration = 1600
                },
                new Section
                {
                    Lesson_Id = level1Lessons[6].Id,
                    Title = "7.2 Cấu trúc câu - Các loại câu trong tiếng anh",
                    Video_Url = "https://res.cloudinary.com/diuljhc03/video/upload/v1764701183/2.mp4_5_e1zrf1.mp4",
                    Theory_Content = "<h3>ORM với EF Core</h3><p>Học cách sử dụng Entity Framework Core để làm việc với database trong .NET.</p>",
                    Sort_Order = 2,
                    Duration = 2200
                },
                new Section
                {
                    Lesson_Id = level1Lessons[6].Id,
                    Title = "7.3 Cấu trúc câu - There và chủ ngữ giả IT",
                    Video_Url = "https://res.cloudinary.com/diuljhc03/video/upload/v1764701177/3.mp4_3_ivux9p.mp4",
                    Theory_Content = "<h3>Database Migrations</h3><p>Học về migrations, cách tạo và cập nhật database schema, seeding data.</p>",
                    Sort_Order = 3,
                    Duration = 1900
                }
            });
                // Lưu tất cả sections vào database
                _context.Sections.AddRange(allSections);
                await _context.SaveChangesAsync();
                //Commit transaction

                await transaction.CommitAsync();
                _logger.LogInformation("Seed database thành công!");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _logger.LogError(ex, "Seed thất bại, rollback toàn bộ.");
                throw;
            }
        }
    }
}
