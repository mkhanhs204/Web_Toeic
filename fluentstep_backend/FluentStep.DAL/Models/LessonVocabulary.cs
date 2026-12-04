namespace FluentStep.DAL.Models;

public class LessonVocabulary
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

    public Lesson Lesson { get; set; } = null!;
}
