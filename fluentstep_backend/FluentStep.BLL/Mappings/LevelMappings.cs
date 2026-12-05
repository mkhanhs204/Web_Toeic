using FluentStep.BLL.DTOs;
using FluentStep.DAL.Models;

namespace FluentStep.BLL.Mappings;

public static class LevelMappings
{
    public static LevelResponseDto ToResponseDto(this Level level) => new()
    {
        Id = level.Id,
        Course_Id = level.CourseId,
        Title = level.Title,
        Description = level.Description,
        Difficulty = level.Difficulty,
        TargetScore = level.TargetScore,
        Price = 0,
        Sort_Order = level.SortOrder,
        Is_Active = level.IsActive
    };
}
