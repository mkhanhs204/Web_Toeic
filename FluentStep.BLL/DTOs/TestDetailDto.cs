namespace FluentStep.BLL.DTOs
{
    public class TestDetailDto
    {
        public int Id { get; set; }

        public int? Lesson_Id { get; set; }
        public int? Level_Id { get; set; }

        public string Title { get; set; } = null!;
        public string? Description { get; set; }

        public int TimeLimit { get; set; }
        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }

        // Thông tin tổng quan để hiển thị list
        public int TotalAttempts { get; set; }
        public double AverageScore { get; set; }
    }
}
