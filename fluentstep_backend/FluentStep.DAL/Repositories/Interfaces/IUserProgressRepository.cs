using FluentStep.DAL.Models;

namespace FluentStep.DAL.Repositories.Interfaces;

public interface IUserProgressRepository
{
    Task<UserSectionProgress?> GetByUserAndSectionAsync(int userId, int sectionId, bool asNoTracking = true, CancellationToken ct = default);
    Task<List<UserSectionProgress>> GetByUserAndCourseAsync(int userId, int courseId, CancellationToken ct = default);
    Task<List<UserSectionProgress>> GetByUserAndLessonAsync(int userId, int lessonId, CancellationToken ct = default);
    Task<int> CountCompletedByCourseAsync(int userId, int courseId, CancellationToken ct = default);
    Task AddAsync(UserSectionProgress progress, CancellationToken ct = default);
}
