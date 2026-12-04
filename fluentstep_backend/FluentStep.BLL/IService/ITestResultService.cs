using FluentStep.BLL.DTOs;

namespace FluentStep.BLL.IService;

public interface ITestResultService
{
    Task<int> SaveTestResultAsync(TestResultDTO testResultDTO, CancellationToken ct = default);
    Task<TestResultDTO> GetTestResultByIdAsync(int testResultId, CancellationToken ct = default);
    Task<TestResultDTO> GetByUserAndTestAsync(int userId, int testId, CancellationToken ct = default);
    Task UpdateTestResultAsync(TestResultDTO dto, CancellationToken ct = default);
}
