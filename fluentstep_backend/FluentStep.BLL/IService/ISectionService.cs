using FluentStep.BLL.DTOs;

namespace FluentStep.BLL.IService;

public interface ISectionService
{
    Task<IEnumerable<SectionResponseDto>> GetAllAsync(CancellationToken ct = default);
    Task<SectionResponseDto> GetByIdAsync(int id, CancellationToken ct = default);
    Task<SectionResponseDto> CreateAsync(SectionDto dto, CancellationToken ct = default);
    Task<IEnumerable<SectionResponseDto>> GetByLessonAsync(int lessonId, CancellationToken ct = default);
    Task<SectionResponseDto> UpdateAsync(int id, SectionDto dto, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}
