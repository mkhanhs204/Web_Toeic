using FluentStep.BLL.DTOs;
using FluentStep.DAL.Models;

namespace FluentStep.BLL.Mappings;

public static class SectionMappings
{
    public static SectionResponseDto ToResponseDto(this Section section) => new()
    {
        Id = section.Id,
        Lesson_Id = section.LessonId,
        Title = section.Title,
        Video_Url = section.VideoUrl ?? string.Empty,
        Document_Url = section.DocumentUrl,
        Theory_Content = section.TheoryContent ?? string.Empty,
        Sort_Order = section.SortOrder,
        Duration = section.DurationSeconds
    };
}
