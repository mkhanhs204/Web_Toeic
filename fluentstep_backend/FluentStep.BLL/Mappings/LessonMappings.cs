using FluentStep.BLL.DTOs;
using FluentStep.DAL.Models;

namespace FluentStep.BLL.Mappings;

public static class LessonMappings
{
    public static LessonResponseDto ToResponseDto(this Lesson lesson) => new()
    {
        Id = lesson.Id,
        Level_Id = lesson.LevelId,
        Title = lesson.Title,
        Sort_Order = lesson.SortOrder,
        DayNumber = lesson.DayNumber,
        Skill = lesson.Skill.ToString(),
        EstimatedMinutes = lesson.EstimatedMinutes
    };

    public static LessonVocabularyDto ToDto(this LessonVocabulary vocab) => new()
    {
        Id = vocab.Id,
        LessonId = vocab.LessonId,
        Word = vocab.Word,
        Phonetic = vocab.Phonetic,
        PartOfSpeech = vocab.PartOfSpeech,
        MeaningVi = vocab.MeaningVi,
        ExampleSentence = vocab.ExampleSentence,
        AudioUrl = vocab.AudioUrl,
        SortOrder = vocab.SortOrder
    };
}
