namespace FluentStep.BLL.DTOs
{
    public class UserProgressResponseDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int CourseId { get; set; }
        public int? LevelId { get; set; }
        public int LessonId { get; set; }
        public int SectionId { get; set; }
        public bool IsCompleted { get; set; }
        public double? ProgressPercent { get; set; }
        public string? PlaybackPosition { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime LastUpdated { get; set; }
        public DateTime? CompletedAt { get; set; }
    }
}
