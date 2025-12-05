using FluentStep.BLL.DTOs;
using FluentStep.BLL.IService;
using FluentStep.DAL.Data;
using FluentStep.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FluentStep.BLL.Service
{
    public class TestResultService : ITestResultService
    {
        private readonly FsaDbContext _context;

        public TestResultService(FsaDbContext context)
        {
            _context = context;
        }

        public async Task<int> SaveTestResultAsync(TestResultDTO testResultDTO)
        {
            // Tạo đối tượng TestResult từ DTO
            var testResult = new TestResult
            {
                User_Id = testResultDTO.UserId,
                Test_Id = testResultDTO.TestId,
                Score = testResultDTO.Score,
                Submitted_At = testResultDTO.SubmittedAt
            };

            // Lưu TestResult vào cơ sở dữ liệu
            _context.TestResults.Add(testResult);
            await _context.SaveChangesAsync();

            // Lưu các câu trả lời của người dùng
            foreach (var answer in testResultDTO.Answers)
            {
                var testAnswer = new TestAnswer
                {
                    Result_Id = testResult.Id,
                    Question_Id = answer.QuestionId,
                    Answer_Id = answer.AnswerId
                };

                _context.TestAnswers.Add(testAnswer);
            }

            await _context.SaveChangesAsync();

            return testResult.Id;
        }

        public async Task<TestResultDTO> GetTestResultByIdAsync(int testResultId)
        {
            var testResult = await _context.TestResults
                .Include(tr => tr.TestAnswers)
                .ThenInclude(ta => ta.Answer)
                .Where(tr => tr.Id == testResultId)
                .Select(tr => new TestResultDTO
                {
                    UserId = tr.User_Id,
                    TestId = tr.Test_Id,
                    Score = tr.Score,
                    SubmittedAt = tr.Submitted_At,
                    Answers = tr.TestAnswers.Select(ta => new AnswerDTO
                    {
                        QuestionId = ta.Question_Id,
                        AnswerId = ta.Answer_Id
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            return testResult;
        }


        public async Task<TestResultDTO?> GetByUserAndTestAsync(int userId, int testId)
        {
            var result = await _context.Set<TestResult>()
                .Include(tr => tr.TestAnswers)
                .FirstOrDefaultAsync(tr =>
                    tr.User_Id == userId &&
                    tr.Test_Id == testId);

            if (result == null)
                return null;

            return new TestResultDTO
            {
                UserId = result.User_Id,
                TestId = result.Test_Id,
                Score = result.Score,
                SubmittedAt = result.Submitted_At,
                Answers = result.TestAnswers.Select(ta => new AnswerDTO
                {
                    QuestionId = ta.Question_Id,
                    AnswerId = ta.Answer_Id
                }).ToList()
            };
        }


        public async Task<bool> UpdateTestResultAsync(TestResultDTO dto)
        {
            var testResult = await _context.TestResults
                .Include(tr => tr.TestAnswers)
                .FirstOrDefaultAsync(tr =>
                    tr.User_Id == dto.UserId &&
                    tr.Test_Id == dto.TestId);

            if (testResult == null)
            {
                return false;
            }

            // update fields
            testResult.Score = dto.Score;
            testResult.Submitted_At = dto.SubmittedAt;

            // clear old answers
            var oldAnswers = testResult.TestAnswers.ToList();
            _context.TestAnswers.RemoveRange(oldAnswers);

            // add new answers
            testResult.TestAnswers = dto.Answers
                .Select(a => new TestAnswer
                {
                    Result_Id = testResult.Id,
                    Question_Id = a.QuestionId,
                    Answer_Id = a.AnswerId
                })
                .ToList();

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
