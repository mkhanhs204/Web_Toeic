namespace FluentStep.BLL.DTOs
{
    public class CourseDTOs
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Thumbnail { get; set; } = string.Empty;
        public string Created_At { get; set; } = string.Empty;
    }

    public class CourseResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Thumbnail { get; set; } = string.Empty;
        public DateTime Created_At { get; set; }
    }

    public class CourseDetailsDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Thumbnail { get; set; } = string.Empty;
        public List<CourseLevelDetailDto> Levels { get; set; } = new();
    }

    public class CourseLevelDetailDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Difficulty { get; set; }
        public int Sort_Order { get; set; }
        public List<CourseLessonDetailDto> Lessons { get; set; } = new();
    }

    public class CourseLessonDetailDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int Sort_Order { get; set; }
        public List<CourseSectionDetailDto> Sections { get; set; } = new();
    }

    public class CourseSectionDetailDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Video_Url { get; set; } = string.Empty;
        public string Theory_Content { get; set; } = string.Empty;
        public int Sort_Order { get; set; }
        public int Duration { get; set; }
    }
}
