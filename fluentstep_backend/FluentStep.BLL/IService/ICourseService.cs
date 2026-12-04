using FluentStep.BLL.DTOs;

namespace FluentStep.BLL.IService;

public interface ICourseService
{
    Task<IEnumerable<CourseResponseDto>> GetAllAsync(CancellationToken ct = default);
    Task<CourseResponseDto> GetByIdAsync(int id, CancellationToken ct = default);
    Task<CourseDetailsDto> GetCourseDetailsAsync(int id, CancellationToken ct = default);
    Task<CourseDetailsDto> GetFirstCourseDetailsAsync(CancellationToken ct = default);
    Task<CourseResponseDto> CreateAsync(CourseDTOs dto, CancellationToken ct = default);
    Task<CourseResponseDto> UpdateAsync(int id, CourseDTOs dto, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}
