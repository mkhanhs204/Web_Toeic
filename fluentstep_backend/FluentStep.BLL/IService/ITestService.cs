using FluentStep.BLL.DTOs;

namespace FluentStep.BLL.IService;

public interface ITestService
{
    Task<TestDetailDto> GetByIdAsync(int id, CancellationToken ct = default);
    Task<TestUploadDto> GetDetailsForEditAsync(int id, CancellationToken ct = default);
    Task<ToeicTestViewDto> GetToeicViewAsync(int id, CancellationToken ct = default);
    Task<List<TestDetailDto>> GetByLessonAsync(int lessonId, CancellationToken ct = default);
    Task<List<TestDetailDto>> GetByLevelAsync(int levelId, CancellationToken ct = default);
    Task<TestDetailDto> UpdateAsync(int id, TestUploadDto dto, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
    Task<List<TestDetailDto>> GetAllAsync(CancellationToken ct = default);
    Task<List<TestDetailDto>> GetByCourseAsync(int courseId, CancellationToken ct = default);
    Task<TestDetailDto> UploadTestAsync(TestUploadDto testUploadDto, int courseId, int levelId, int lessonId, CancellationToken ct = default);
    Task<TestDetailDto> CreateToeicTestAsync(ToeicTestUpsertDto dto, CancellationToken ct = default);
    Task<TestDetailDto> UpdateToeicTestAsync(int id, ToeicTestUpsertDto dto, CancellationToken ct = default);
}
