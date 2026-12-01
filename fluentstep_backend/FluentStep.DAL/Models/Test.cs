namespace FluentStep.DAL.Models
{
    using FluentStep.DAL.Models;

    public class Test
    {
        public int Id { get; set; }

        // Quan hệ tới Lesson / Level (tùy loại test)
        public int? Lesson_Id { get; set; }
        public int? Level_Id { get; set; }

        // Thông tin hiển thị
        public string Title { get; set; } = null!;
        public string? Description { get; set; }

        // Cấu hình bài test
        public int TimeLimit { get; set; }       // phút
        public bool IsActive { get; set; } = true;

        // Audit
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public Lesson? Lesson { get; set; }
        public Level? Level { get; set; }
        public ICollection<Question> Questions { get; set; } = new List<Question>();
        public ICollection<TestResult> TestResults { get; set; } = new List<TestResult>();
    }
}
