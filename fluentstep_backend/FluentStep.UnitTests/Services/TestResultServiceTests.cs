using FluentStep.BLL.DTOs;
using FluentStep.BLL.Service;
using FluentStep.DAL.Models;
using FluentStep.DAL.Repositories.Interfaces;
using FluentStep.Shared.Enums;
using FluentStep.Shared.Exceptions;
using Moq;

namespace FluentStep.UnitTests.Services;

public class TestResultServiceTests
{
    private readonly Mock<IUnitOfWork> _uowMock = new();
    private readonly Mock<ITestRepository> _testsMock = new();
    private readonly Mock<ITestResultRepository> _testResultsMock = new();
    private readonly Mock<IUserLevelRepository> _userLevelsMock = new();
    private readonly Mock<ILevelRepository> _levelsMock = new();
    private readonly TestResultService _sut;

    public TestResultServiceTests()
    {
        _uowMock.Setup(u => u.Tests).Returns(_testsMock.Object);
        _uowMock.Setup(u => u.TestResults).Returns(_testResultsMock.Object);
        _uowMock.Setup(u => u.UserLevels).Returns(_userLevelsMock.Object);
        _uowMock.Setup(u => u.Levels).Returns(_levelsMock.Object);

        _sut = new TestResultService(_uowMock.Object);
    }

    [Fact]
    public async Task SaveTestResultAsync_ShouldScaleToeicScoresAndUnlockNextLevel_WhenCheckpointPassed()
    {
        var test = BuildSampleToeicTest(TestType.LevelCheckpoint, levelId: 10, passScore: 600);
        _testsMock.Setup(r => r.GetWithQuestionsAndAnswersAsync(1, false, true, It.IsAny<CancellationToken>()))
            .ReturnsAsync(test);

        var currentUserLevel = new UserLevel { UserId = 3, LevelId = 10, Status = LevelProgressStatus.InProgress };
        _userLevelsMock.Setup(r => r.GetAsync(3, 10, false, It.IsAny<CancellationToken>()))
            .ReturnsAsync(currentUserLevel);
        _levelsMock.Setup(r => r.GetByIdAsync(10, true, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Level { Id = 10, CourseId = 1, SortOrder = 1 });
        _levelsMock.Setup(r => r.GetByCourseAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Level>
            {
                new() { Id = 10, CourseId = 1, SortOrder = 1 },
                new() { Id = 11, CourseId = 1, SortOrder = 2 }
            });
        _userLevelsMock.Setup(r => r.GetAsync(3, 11, false, It.IsAny<CancellationToken>()))
            .ReturnsAsync((UserLevel?)null);

        TestResult? savedResult = null;
        _testResultsMock.Setup(r => r.AddAsync(It.IsAny<TestResult>(), It.IsAny<CancellationToken>()))
            .Callback<TestResult, CancellationToken>((tr, _) =>
            {
                tr.Id = 555;
                savedResult = tr;
            })
            .Returns(Task.CompletedTask);

        UserLevel? unlockedNextLevel = null;
        _userLevelsMock.Setup(r => r.AddAsync(It.IsAny<UserLevel>(), It.IsAny<CancellationToken>()))
            .Callback<UserLevel, CancellationToken>((ul, _) => unlockedNextLevel = ul)
            .Returns(Task.CompletedTask);

        var dto = new TestResultDTO
        {
            UserId = 3,
            TestId = 1,
            Answers = new List<AnswerDTO>
            {
                new() { QuestionId = 101, AnswerId = 1001 }, // Listening correct (1/1 -> 495)
                new() { QuestionId = 102, AnswerId = 1003 }, // Reading correct (1/2 -> 250)
                new() { QuestionId = 103, AnswerId = 1006 }  // Reading wrong
            }
        };

        var resultId = await _sut.SaveTestResultAsync(dto);

        Assert.Equal(555, resultId);
        Assert.NotNull(savedResult);
        Assert.Equal(3, savedResult!.TotalQuestions);
        Assert.Equal(2, savedResult.CorrectCount);
        Assert.Equal(1, savedResult.ListeningCorrect);
        Assert.Equal(1, savedResult.ReadingCorrect);
        Assert.Equal(495, savedResult.ListeningScore);
        Assert.Equal(250, savedResult.ReadingScore);
        Assert.Equal(745, savedResult.TotalScore);
        Assert.True(savedResult.IsPassed);

        Assert.Equal(LevelProgressStatus.Completed, currentUserLevel.Status);
        Assert.NotNull(unlockedNextLevel);
        Assert.Equal(11, unlockedNextLevel!.LevelId);
        Assert.Equal(LevelProgressStatus.InProgress, unlockedNextLevel.Status);

        _uowMock.Verify(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _uowMock.Verify(u => u.CommitTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _uowMock.Verify(u => u.RollbackTransactionAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task SaveTestResultAsync_ShouldAllowBlankAnswersAndNotUnlockNextLevel_WhenFailed()
    {
        var test = BuildSampleToeicTest(TestType.LevelCheckpoint, levelId: 10, passScore: 600);
        _testsMock.Setup(r => r.GetWithQuestionsAndAnswersAsync(1, false, true, It.IsAny<CancellationToken>()))
            .ReturnsAsync(test);

        TestResult? savedResult = null;
        _testResultsMock.Setup(r => r.AddAsync(It.IsAny<TestResult>(), It.IsAny<CancellationToken>()))
            .Callback<TestResult, CancellationToken>((tr, _) =>
            {
                tr.Id = 556;
                savedResult = tr;
            })
            .Returns(Task.CompletedTask);

        var dto = new TestResultDTO
        {
            UserId = 3,
            TestId = 1,
            Answers = new List<AnswerDTO>
            {
                new() { QuestionId = 101, AnswerId = null }, // skipped
                new() { QuestionId = 102, AnswerId = null }, // skipped
                new() { QuestionId = 103, AnswerId = 1006 }  // wrong
            }
        };

        await _sut.SaveTestResultAsync(dto);

        Assert.NotNull(savedResult);
        Assert.Equal(0, savedResult!.CorrectCount);
        Assert.Equal(5, savedResult.ListeningScore);
        Assert.Equal(5, savedResult.ReadingScore);
        Assert.Equal(10, savedResult.TotalScore);
        Assert.False(savedResult.IsPassed);
        Assert.Contains(savedResult.TestAnswers, a => a.SelectedAnswerId == null && !a.IsCorrect);

        _userLevelsMock.Verify(r => r.AddAsync(It.IsAny<UserLevel>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task SaveTestResultAsync_ShouldRollbackTransaction_WhenSaveChangesThrows()
    {
        var test = BuildSampleToeicTest(TestType.FullTest, levelId: null, passScore: null);
        _testsMock.Setup(r => r.GetWithQuestionsAndAnswersAsync(1, false, true, It.IsAny<CancellationToken>()))
            .ReturnsAsync(test);
        _uowMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("DB error"));

        await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.SaveTestResultAsync(new TestResultDTO
        {
            UserId = 1,
            TestId = 1,
            Answers = new List<AnswerDTO>()
        }));

        _uowMock.Verify(u => u.RollbackTransactionAsync(It.IsAny<CancellationToken>()), Times.Once);
        _uowMock.Verify(u => u.CommitTransactionAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task SaveTestResultAsync_ShouldThrowNotFoundException_WhenTestDoesNotExist()
    {
        _testsMock.Setup(r => r.GetWithQuestionsAndAnswersAsync(999, false, true, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Test?)null);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            _sut.SaveTestResultAsync(new TestResultDTO { UserId = 1, TestId = 999 }));
    }

    [Fact]
    public async Task SaveTestResultAsync_ShouldGradeFillInBlankCaseInsensitivelyAndPersistTextAnswer()
    {
        var test = new Test
        {
            Id = 2,
            Title = "Fill-in-blank Practice",
            TestType = TestType.LessonPractice,
            QuestionGroups = new List<QuestionGroup>
            {
                new()
                {
                    Id = 10,
                    PartNumber = 5,
                    Skill = SkillType.Reading,
                    Questions = new List<Question>
                    {
                        new()
                        {
                            Id = 501,
                            QuestionNumber = 1,
                            QuestionType = QuestionType.FillInBlank,
                            Answers = new List<Answer>
                            {
                                new() { Id = 5001, OptionLabel = "FILL", AnswerText = "goes|went", IsCorrect = true }
                            }
                        },
                        new()
                        {
                            Id = 502,
                            QuestionNumber = 2,
                            QuestionType = QuestionType.FillInBlank,
                            Answers = new List<Answer>
                            {
                                new() { Id = 5002, OptionLabel = "FILL", AnswerText = "are", IsCorrect = true }
                            }
                        }
                    }
                }
            }
        };

        TestResult? savedResult = null;
        _testsMock.Setup(r => r.GetWithQuestionsAndAnswersAsync(2, false, true, It.IsAny<CancellationToken>()))
            .ReturnsAsync(test);
        _testResultsMock.Setup(r => r.AddAsync(It.IsAny<TestResult>(), It.IsAny<CancellationToken>()))
            .Callback<TestResult, CancellationToken>((tr, _) =>
            {
                tr.Id = 77;
                savedResult = tr;
            })
            .Returns(Task.CompletedTask);
        _uowMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        var id = await _sut.SaveTestResultAsync(new TestResultDTO
        {
            UserId = 1,
            TestId = 2,
            Answers = new List<AnswerDTO>
            {
                new() { QuestionId = 501, AnswerId = null, TextAnswer = "  WENT  " },
                new() { QuestionId = 502, AnswerId = null, TextAnswer = "is" }
            }
        });

        Assert.Equal(77, id);
        Assert.NotNull(savedResult);
        Assert.Equal(2, savedResult!.TotalQuestions);
        Assert.Equal(1, savedResult.CorrectCount);
        Assert.Contains(savedResult.TestAnswers, a => a.QuestionId == 501 && a.IsCorrect && a.TextAnswer == "WENT");
        Assert.Contains(savedResult.TestAnswers, a => a.QuestionId == 502 && !a.IsCorrect && a.TextAnswer == "is");
    }

    private static Test BuildSampleToeicTest(TestType testType, int? levelId, int? passScore)
    {
        return new Test
        {
            Id = 1,
            Title = "TOEIC Sample",
            TestType = testType,
            LevelId = levelId,
            PassScore = passScore,
            QuestionGroups = new List<QuestionGroup>
            {
                new()
                {
                    Id = 1,
                    PartNumber = 1,
                    Skill = SkillType.Listening,
                    Questions = new List<Question>
                    {
                        new()
                        {
                            Id = 101,
                            Answers = new List<Answer>
                            {
                                new() { Id = 1001, IsCorrect = true },
                                new() { Id = 1002, IsCorrect = false }
                            }
                        }
                    }
                },
                new()
                {
                    Id = 2,
                    PartNumber = 5,
                    Skill = SkillType.Reading,
                    Questions = new List<Question>
                    {
                        new()
                        {
                            Id = 102,
                            Answers = new List<Answer>
                            {
                                new() { Id = 1003, IsCorrect = true },
                                new() { Id = 1004, IsCorrect = false }
                            }
                        },
                        new()
                        {
                            Id = 103,
                            Answers = new List<Answer>
                            {
                                new() { Id = 1005, IsCorrect = true },
                                new() { Id = 1006, IsCorrect = false }
                            }
                        }
                    }
                }
            }
        };
    }
}
