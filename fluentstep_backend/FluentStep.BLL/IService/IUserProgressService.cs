using FluentStep.BLL.DTOs;

namespace FluentStep.BLL.IService;

public interface IUserProgressService
{
    Task<UserProgressResponseDto> UpdateProgressAsync(ProgressUpdateDto dto, CancellationToken ct = default);
    Task CompleteSectionAsync(int userId, int sectionId, CancellationToken ct = default);
    Task<CourseProgressDto> GetCourseProgressAsync(int userId, int courseId, CancellationToken ct = default);
    Task<List<UserProgressResponseDto>> GetLessonProgressAsync(int userId, int lessonId, CancellationToken ct = default);
    Task<UserProgressResponseDto> GetSectionProgressAsync(int userId, int sectionId, CancellationToken ct = default);
}
