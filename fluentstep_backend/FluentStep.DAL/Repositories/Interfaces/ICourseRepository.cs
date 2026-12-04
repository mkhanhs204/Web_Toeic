using FluentStep.DAL.Models;
using FluentStep.Shared.Enums;

namespace FluentStep.DAL.Repositories.Interfaces;

public interface ICourseRepository
{
    Task<List<Course>> GetAllAsync(CancellationToken ct = default);
    Task<List<Course>> GetPublishedByExamTypeAsync(ExamType examType, CancellationToken ct = default);
    Task<Course?> GetByIdAsync(int id, bool asNoTracking = true, CancellationToken ct = default);
    Task<Course?> GetBySlugAsync(string slug, CancellationToken ct = default);
    Task<Course?> GetWithDetailsAsync(int id, CancellationToken ct = default);
    Task<Course?> GetFirstWithDetailsAsync(CancellationToken ct = default);
    Task<int> CountAsync(CancellationToken ct = default);
    Task AddAsync(Course course, CancellationToken ct = default);
    void Remove(Course course);
}
