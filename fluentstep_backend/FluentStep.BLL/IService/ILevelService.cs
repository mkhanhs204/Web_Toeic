using FluentStep.BLL.DTOs;

namespace FluentStep.BLL.IService;

public interface ILevelService
{
    Task<IEnumerable<LevelResponseDto>> GetAllAsync(CancellationToken ct = default);
    Task<LevelResponseDto> GetByIdAsync(int id, CancellationToken ct = default);
    Task<LevelResponseDto> CreateAsync(LevelCreateDto dto, CancellationToken ct = default);
    Task<LevelResponseDto> UpdateAsync(int id, LevelUpdateDto dto, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
    Task<IEnumerable<LevelResponseDto>> GetByCourseAsync(int courseId, CancellationToken ct = default);
    Task RestoreAsync(int id, CancellationToken ct = default);
}
