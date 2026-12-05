using FluentStep.BLL.DTOs;
using FluentStep.DAL.Models;

namespace FluentStep.BLL.Mappings;

public static class CourseMappings
{
    public static CourseResponseDto ToResponseDto(this Course course) => new()
    {
        Id = course.Id,
        Title = course.Title,
        Description = course.Description,
        Thumbnail = course.ThumbnailUrl ?? string.Empty,
        Created_At = course.CreatedAt
    };

    public static CourseDetailsDto ToDetailsDto(this Course course) => new()
    {
        Id = course.Id,
        Title = course.Title,
        Description = course.Description,
        Thumbnail = course.ThumbnailUrl ?? string.Empty,
        Levels = course.Levels?
            .OrderBy(l => l.SortOrder)
            .Select(l => new CourseLevelDetailDto
            {
                Id = l.Id,
                Title = l.Title,
                Description = l.Description,
                Difficulty = l.Difficulty,
                TargetScore = l.TargetScore,
                Sort_Order = l.SortOrder,
                Lessons = l.Lessons?
                    .OrderBy(les => les.SortOrder)
                    .Select(les => new CourseLessonDetailDto
                    {
                        Id = les.Id,
                        Title = les.Title,
                        DayNumber = les.DayNumber,
                        Skill = les.Skill.ToString(),
                        EstimatedMinutes = les.EstimatedMinutes,
                        Sort_Order = les.SortOrder,
                        Sections = les.Sections?
                            .OrderBy(s => s.SortOrder)
                            .Select(s => new CourseSectionDetailDto
                            {
                                Id = s.Id,
                                Title = s.Title,
                                Video_Url = s.VideoUrl ?? string.Empty,
                                Document_Url = s.DocumentUrl,
                                Theory_Content = s.TheoryContent ?? string.Empty,
                                Sort_Order = s.SortOrder,
                                Duration = s.DurationSeconds
                            })
                            .ToList() ?? new()
                    })
                    .ToList() ?? new()
            })
            .ToList() ?? new()
    };
}
