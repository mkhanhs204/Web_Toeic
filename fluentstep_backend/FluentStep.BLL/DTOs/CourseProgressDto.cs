namespace FluentStep.BLL.DTOs
{
    public class CourseProgressDto
    {
        public int CourseId { get; set; }
        public double ProgressPercent { get; set; }
        public List<UserProgressResponseDto> Details { get; set; } = new();
    }
}
