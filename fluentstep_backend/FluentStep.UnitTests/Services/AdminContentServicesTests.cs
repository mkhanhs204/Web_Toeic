using FluentStep.BLL.DTOs;
using FluentStep.BLL.Service;
using FluentStep.DAL.Caching;
using FluentStep.DAL.Models;
using FluentStep.DAL.Repositories.Interfaces;
using FluentStep.Shared.Enums;
using FluentStep.Shared.Exceptions;
using Moq;

namespace FluentStep.UnitTests.Services;

public class AdminContentServicesTests
{
    private readonly Mock<IUnitOfWork> _uowMock = new();
    private readonly Mock<ICacheService> _cacheMock = new();

    [Fact]
    public async Task AddVocabularyAsync_ShouldAddWordAndInvalidateCourseCache()
    {
        var lessonsMock = new Mock<ILessonRepository>();
        var vocabMock = new Mock<ILessonVocabularyRepository>();
        _uowMock.Setup(u => u.Lessons).Returns(lessonsMock.Object);
        _uowMock.Setup(u => u.LessonVocabularies).Returns(vocabMock.Object);

        lessonsMock.Setup(r => r.GetByIdAsync(1, true, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Lesson { Id = 1, Title = "Day 1" });
        vocabMock.Setup(r => r.GetByLessonAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<LessonVocabulary>());

        LessonVocabulary? captured = null;
        vocabMock.Setup(r => r.AddAsync(It.IsAny<LessonVocabulary>(), It.IsAny<CancellationToken>()))
            .Callback<LessonVocabulary, CancellationToken>((v, _) =>
            {
                v.Id = 10;
                captured = v;
            })
            .Returns(Task.CompletedTask);

        var sut = new LessonService(_uowMock.Object, _cacheMock.Object);
        var result = await sut.AddVocabularyAsync(1, new LessonVocabularyUpsertDto
        {
            Word = "  reimburse ",
            Phonetic = "/ˌriː.ɪmˈbɜːrs/",
            PartOfSpeech = "verb",
            MeaningVi = "Hoàn lại tiền",
            ExampleSentence = "The company reimburses expenses."
        });

        Assert.NotNull(captured);
        Assert.Equal("reimburse", captured!.Word);
        Assert.Equal(1, captured.SortOrder);
        Assert.Equal(10, result.Id);
        _cacheMock.Verify(c => c.RemoveByPrefixAsync("courses:", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task AddVocabularyAsync_ShouldThrowBadRequest_WhenWordMissing()
    {
        var lessonsMock = new Mock<ILessonRepository>();
        _uowMock.Setup(u => u.Lessons).Returns(lessonsMock.Object);
        lessonsMock.Setup(r => r.GetByIdAsync(1, true, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Lesson { Id = 1 });

        var sut = new LessonService(_uowMock.Object, _cacheMock.Object);

        await Assert.ThrowsAsync<BadRequestException>(() => sut.AddVocabularyAsync(1, new LessonVocabularyUpsertDto
        {
            Word = " ",
            MeaningVi = "Nghĩa"
        }));
    }

    [Fact]
    public async Task CreateToeicTestAsync_ShouldBuildMultiPartGroupsWithMediaAndInvalidateCache()
    {
        var testsMock = new Mock<ITestRepository>();
        _uowMock.Setup(u => u.Tests).Returns(testsMock.Object);

        Test? capturedTest = null;
        testsMock.Setup(r => r.AddAsync(It.IsAny<Test>(), It.IsAny<CancellationToken>()))
            .Callback<Test, CancellationToken>((t, _) =>
            {
                t.Id = 88;
                capturedTest = t;
            })
            .Returns(Task.CompletedTask);

        var sut = new TestService(_uowMock.Object, _cacheMock.Object);
        var dto = new ToeicTestUpsertDto
        {
            CourseId = 1,
            LevelId = 2,
            Title = "Checkpoint 2",
            TestType = "LevelCheckpoint",
            TimeLimitMinutes = 45,
            PassScore = 600,
            QuestionGroups = new List<QuestionGroupUpsertDto>
            {
                new()
                {
                    PartNumber = 1,
                    AudioUrl = "https://cdn.test/part1.mp3",
                    ImageUrl = "https://cdn.test/part1.jpg",
                    Transcript = "(A) Meeting",
                    SortOrder = 1,
                    Questions = new List<ToeicQuestionUpsertDto>
                    {
                        new()
                        {
                            QuestionNumber = 1,
                            QuestionText = "Photo Q1",
                            Explanation = "A matches photo",
                            Answers = new List<ToeicAnswerUpsertDto>
                            {
                                new() { OptionLabel = "A", AnswerText = "Opt A", IsCorrect = true },
                                new() { OptionLabel = "B", AnswerText = "Opt B", IsCorrect = false }
                            }
                        }
                    }
                },
                new()
                {
                    PartNumber = 7,
                    PassageContent = "Email body...",
                    SortOrder = 2,
                    Questions = new List<ToeicQuestionUpsertDto>
                    {
                        new()
                        {
                            QuestionNumber = 2,
                            QuestionText = "Why email?",
                            Explanation = "Venue renovation",
                            Answers = new List<ToeicAnswerUpsertDto>
                            {
                                new() { OptionLabel = "A", AnswerText = "Budget", IsCorrect = false },
                                new() { OptionLabel = "B", AnswerText = "Renovation", IsCorrect = true }
                            }
                        }
                    }
                }
            }
        };

        var result = await sut.CreateToeicTestAsync(dto);

        Assert.NotNull(capturedTest);
        Assert.Equal(TestType.LevelCheckpoint, capturedTest!.TestType);
        Assert.Equal(600, capturedTest.PassScore);
        Assert.Equal(2, capturedTest.TotalQuestions);
        Assert.Equal(2, capturedTest.QuestionGroups.Count);
        Assert.Equal(SkillType.Listening, capturedTest.QuestionGroups.First().Skill);
        Assert.Equal(SkillType.Reading, capturedTest.QuestionGroups.Last().Skill);
        Assert.Equal(88, result.Id);
        _cacheMock.Verify(c => c.RemoveByPrefixAsync("tests:", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task LevelCreateAsync_ShouldPersistExplicitTargetScore()
    {
        var levelsMock = new Mock<ILevelRepository>();
        _uowMock.Setup(u => u.Levels).Returns(levelsMock.Object);
        levelsMock.Setup(r => r.GetMaxSortOrderByCourseAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(2);

        Level? captured = null;
        levelsMock.Setup(r => r.AddAsync(It.IsAny<Level>(), It.IsAny<CancellationToken>()))
            .Callback<Level, CancellationToken>((l, _) => captured = l)
            .Returns(Task.CompletedTask);

        var sut = new LevelService(_uowMock.Object, _cacheMock.Object);
        var res = await sut.CreateAsync(new LevelCreateDto
        {
            Course_Id = 1,
            Title = "Stage 3",
            Description = "Advanced",
            Difficulty = 3,
            TargetScore = 850
        });

        Assert.NotNull(captured);
        Assert.Equal(850, captured!.TargetScore);
        Assert.Equal(850, res.TargetScore);
    }
}
