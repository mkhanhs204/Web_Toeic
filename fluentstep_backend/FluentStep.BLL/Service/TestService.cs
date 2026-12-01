using FluentStep.BLL.DTOs;
using FluentStep.BLL.IService;
using FluentStep.DAL.Data;
using FluentStep.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FluentStep.BLL.Service
{
    public class TestService : ITestService
    {
        private readonly FsaDbContext _context;

        public TestService(FsaDbContext context)
        {
            _context = context;
        }

        // Upload new test with questions and answers
        public async Task<TestDetailDto> UploadTestAsync(TestUploadDto testUploadDto, int courseId, int levelId, int lessonId)
        {
            // Create a new test
            var test = new Test
            {
                Title = testUploadDto.Title,
                TimeLimit = testUploadDto.TimeLimit,
                Description = testUploadDto.Description,
                Level_Id = levelId,
                Lesson_Id = lessonId,
                Questions = new List<Question>()
            };

            // Iterate through the questions and create corresponding question and answers
            foreach (var questionDto in testUploadDto.Questions)
            {
                var question = new Question
                {
                    Question_Text = questionDto.QuestionText,
                    Answers = new List<Answer>()
                };

                // Iterate through answers for each question
                foreach (var answerDto in questionDto.Answers)
                {
                    var answer = new Answer
                    {
                        Answer_Text = answerDto.AnswerText,
                        Is_Correct = answerDto.IsCorrect
                    };

                    question.Answers.Add(answer);
                }

                test.Questions.Add(question);
            }

            // Save the test to the database
            _context.Tests.Add(test);
            await _context.SaveChangesAsync();

            return await BuildDetailDtoAsync(test.Id);
        }

        // Get all active tests
        public async Task<List<TestDetailDto>> GetAllAsync()
        {
            var tests = await _context.Tests
                .Where(t => t.IsActive)  // Only get active tests
                .ToListAsync();

            var result = new List<TestDetailDto>();
            foreach (var t in tests)
            {
                result.Add(await BuildDetailDtoAsync(t.Id));
            }

            return result;
        }

        // Get tests by course ID
        public async Task<List<TestDetailDto>> GetByCourseAsync(int courseId)
        {
            var tests = await _context.Tests
                .Where(t => t.Level.Course_Id == courseId && t.IsActive) // Filter tests by Course_Id
                .ToListAsync();

            var result = new List<TestDetailDto>();
            foreach (var t in tests)
            {
                result.Add(await BuildDetailDtoAsync(t.Id));
            }

            return result;
        }

        // Get test by ID
        public async Task<TestDetailDto?> GetByIdAsync(int id)
        {
            var test = await _context.Tests
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == id && t.IsActive);

            if (test == null) return null;

            return await BuildDetailDtoAsync(id);
        }

        // Get all tests by lesson ID
        public async Task<List<TestDetailDto>> GetByLessonAsync(int lessonId)
        {
            var tests = await _context.Tests
                .Where(t => t.Lesson_Id == lessonId && t.IsActive)
                .ToListAsync();

            var result = new List<TestDetailDto>();
            foreach (var t in tests)
            {
                result.Add(await BuildDetailDtoAsync(t.Id));
            }

            return result;
        }

        // Get all tests by level ID
        public async Task<List<TestDetailDto>> GetByLevelAsync(int levelId)
        {
            var tests = await _context.Tests
                 .Where(t => t.Level_Id == levelId
                 && t.IsActive
                 && t.Lesson_Id == 0)
                .ToListAsync();

            var result = new List<TestDetailDto>();
            foreach (var t in tests)
            {
                result.Add(await BuildDetailDtoAsync(t.Id));
            }

            return result;
        }

        // Update an existing test
        public async Task<TestDetailDto> UpdateAsync(int id, TestUploadDto dto)
        {
            // Get test with questions and answers
            var test = await _context.Tests
                .Include(t => t.Questions)
                    .ThenInclude(q => q.Answers)
                .FirstOrDefaultAsync(t => t.Id == id && t.IsActive);

            if (test == null) throw new KeyNotFoundException("Test not found.");

            // Update test details
            test.Lesson_Id = dto.Lesson_Id;
            test.Level_Id = dto.Level_Id;
            test.Title = dto.Title;
            test.Description = dto.Description;
            test.TimeLimit = dto.TimeLimit;

            // Remove old questions and answers
            if (test.Questions != null && test.Questions.Any())
            {
                _context.Answers.RemoveRange(test.Questions.SelectMany(q => q.Answers));
                _context.Questions.RemoveRange(test.Questions);
            }

            // Add new questions and answers
            if (dto.Questions != null && dto.Questions.Any())
            {
                test.Questions = dto.Questions.Select(q => new Question
                {
                    Question_Text = q.QuestionText,
                    Answers = q.Answers.Select(a => new Answer
                    {
                        Answer_Text = a.AnswerText,
                        Is_Correct = a.IsCorrect
                    }).ToList()
                }).ToList();
            }

            await _context.SaveChangesAsync();

            // Return updated test details
            return await BuildDetailDtoAsync(id);
        }

        // Soft delete a test
        public async Task DeleteAsync(int id)
        {
            var test = await _context.Tests.FirstOrDefaultAsync(t => t.Id == id);
            if (test == null) return;

            test.IsActive = false;

            await _context.SaveChangesAsync();
        }

        // Build detailed DTO for a test
        private async Task<TestDetailDto> BuildDetailDtoAsync(int testId)
        {
            var test = await _context.Tests
                .AsNoTracking()
                .FirstAsync(t => t.Id == testId);

            var results = await _context.TestResults
                .Where(r => r.Test_Id == testId)
                .ToListAsync();

            var detail = new TestDetailDto
            {
                Id = test.Id,
                Lesson_Id = test.Lesson_Id,
                Level_Id = test.Level_Id,
                Title = test.Title,
                Description = test.Description,
                TimeLimit = test.TimeLimit,
                IsActive = test.IsActive,
                CreatedAt = test.CreatedAt,
                TotalAttempts = results.Count,
                AverageScore = results.Any() ? results.Average(r => r.Score) : 0
            };

            return detail;
        }
    }
}
