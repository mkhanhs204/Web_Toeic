using FluentStep.BLL.DTOs;
using FluentStep.DAL.Models;

namespace FluentStep.BLL.Mappings;

public static class UserProgressMappings
{
    public static UserProgressResponseDto ToResponseDto(this UserSectionProgress progress) => new()
    {
        Id = progress.SectionId,
        UserId = progress.UserId,
        CourseId = progress.Section?.Lesson?.Level?.CourseId ?? 0,
        LevelId = progress.Section?.Lesson?.LevelId,
        LessonId = progress.Section?.LessonId ?? 0,
        SectionId = progress.SectionId,
        IsCompleted = progress.IsCompleted,
        ProgressPercent = (double)progress.ProgressPercent,
        PlaybackPosition = TimeSpan.FromSeconds(progress.PlaybackPositionSeconds).ToString(@"hh\:mm\:ss"),
        StartedAt = progress.LastAccessedAt,
        LastUpdated = progress.LastAccessedAt,
        CompletedAt = progress.CompletedAt
    };
}
