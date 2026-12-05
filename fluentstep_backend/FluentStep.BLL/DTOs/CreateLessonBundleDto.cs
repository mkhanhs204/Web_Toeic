namespace FluentStep.BLL.DTOs
{
    public class CreateLessonBundleDto
    {
        public int Level_Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int? DayNumber { get; set; }
        public string? Skill { get; set; }
        public int? EstimatedMinutes { get; set; }

        public List<CreateSectionDto> Sections { get; set; } = new();
        public List<LessonVocabularyUpsertDto>? Vocabularies { get; set; }
    }

    public class CreateSectionDto
    {
        public string Title { get; set; } = string.Empty;
        public string Video_Url { get; set; } = string.Empty;
        public string? Document_Url { get; set; }
        public string Theory_Content { get; set; } = string.Empty;
        public int Duration { get; set; }
    }
}
