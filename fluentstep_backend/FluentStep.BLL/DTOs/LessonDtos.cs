namespace FluentStep.BLL.DTOs
{
    public class LessonDtos
    {
        public int Level_Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int Sort_Order { get; set; }
        public int? DayNumber { get; set; }
        public string? Skill { get; set; }
        public int? EstimatedMinutes { get; set; }
    }

    public class LessonResponseDto
    {
        public int Id { get; set; }
        public int Level_Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int Sort_Order { get; set; }
        public int DayNumber { get; set; }
        public string Skill { get; set; } = string.Empty;
        public int EstimatedMinutes { get; set; }
    }

    public class LessonVocabularyDto
    {
        public int Id { get; set; }
        public int LessonId { get; set; }
        public string Word { get; set; } = string.Empty;
        public string? Phonetic { get; set; }
        public string? PartOfSpeech { get; set; }
        public string MeaningVi { get; set; } = string.Empty;
        public string? ExampleSentence { get; set; }
        public string? AudioUrl { get; set; }
        public int SortOrder { get; set; }
    }

    public class LessonVocabularyUpsertDto
    {
        public string Word { get; set; } = string.Empty;
        public string? Phonetic { get; set; }
        public string? PartOfSpeech { get; set; }
        public string MeaningVi { get; set; } = string.Empty;
        public string? ExampleSentence { get; set; }
        public string? AudioUrl { get; set; }
        public int SortOrder { get; set; } = 1;
    }
}
