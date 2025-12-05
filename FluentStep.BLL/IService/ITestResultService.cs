using FluentStep.BLL.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FluentStep.BLL.IService
{
    public interface ITestResultService
    {
        Task<int> SaveTestResultAsync(TestResultDTO testResultDTO);
        Task<TestResultDTO> GetTestResultByIdAsync(int testResultId);
        Task<TestResultDTO?> GetByUserAndTestAsync(int userId, int testId);
        Task<bool> UpdateTestResultAsync(TestResultDTO dto);
    }
}
