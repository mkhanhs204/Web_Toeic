using FluentStep.BLL.DTOs;

namespace FluentStep.BLL.IService;

public interface ILessonService
{
    Task<IEnumerable<LessonResponseDto>> GetAllAsync(CancellationToken ct = default);
    Task<LessonResponseDto> GetByIdAsync(int id, CancellationToken ct = default);
    Task<LessonResponseDto> CreateAsync(LessonDtos dto, CancellationToken ct = default);
    Task<LessonResponseDto> UpdateAsync(int id, LessonDtos dto, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
    Task<IEnumerable<LessonResponseDto>> GetByLevelAsync(int levelId, CancellationToken ct = default);
    Task<IEnumerable<LessonVocabularyDto>> GetVocabulariesAsync(int lessonId, CancellationToken ct = default);
}
