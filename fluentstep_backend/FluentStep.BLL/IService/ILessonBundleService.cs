using FluentStep.BLL.DTOs;

namespace FluentStep.BLL.IService;

public interface ILessonBundleService
{
    Task<int> CreateLessonBundleAsync(CreateLessonBundleDto dto, CancellationToken ct = default);
}
