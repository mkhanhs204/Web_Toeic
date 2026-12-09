using FluentStep.BLL.DTOs;
using FluentStep.BLL.Validators;

namespace FluentStep.UnitTests.Validators;

public class DomainValidatorsTests
{
    [Fact]
    public void UserCreateDtoValidator_ShouldFail_WhenEmailInvalidOrPasswordTooShort()
    {
        var validator = new UserCreateDtoValidator();
        var result = validator.Validate(new UserCreateDto
        {
            Full_Name = "",
            Email = "bad-email",
            Password_Hash = "123"
        });

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(UserCreateDto.Full_Name));
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(UserCreateDto.Email));
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(UserCreateDto.Password_Hash));
    }

    [Fact]
    public void UserUpdateValidator_ShouldAllowEmptyPassword_WhenUpdatingProfileOnly()
    {
        var validator = new UserUpdateValidator();
        var result = validator.Validate(new UserUpdate
        {
            Full_Name = "Nguyen Van B",
            Email = "b@fluentstep.test",
            Password_Hash = null
        });

        Assert.True(result.IsValid);
    }

    [Fact]
    public void ToeicTestUpsertDtoValidator_ShouldFail_WhenPartNumberOutOfRangeOrNoCorrectAnswer()
    {
        var validator = new ToeicTestUpsertDtoValidator();
        var dto = new ToeicTestUpsertDto
        {
            Title = "TOEIC Mini Test",
            TimeLimitMinutes = 20,
            QuestionGroups = new List<QuestionGroupUpsertDto>
            {
                new()
                {
                    PartNumber = 9,
                    Questions = new List<ToeicQuestionUpsertDto>
                    {
                        new()
                        {
                            QuestionNumber = 1,
                            Answers = new List<ToeicAnswerUpsertDto>
                            {
                                new() { AnswerText = "A", IsCorrect = false },
                                new() { AnswerText = "B", IsCorrect = false }
                            }
                        }
                    }
                }
            }
        };

        var result = validator.Validate(dto);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.ErrorMessage.Contains("1 đến 7"));
        Assert.Contains(result.Errors, e => e.ErrorMessage.Contains("1 đáp án đúng"));
    }

    [Fact]
    public void ToeicTestUpsertDtoValidator_ShouldPass_WhenValidToeicPayload()
    {
        var validator = new ToeicTestUpsertDtoValidator();
        var dto = new ToeicTestUpsertDto
        {
            Title = "TOEIC Part 5 Practice",
            TimeLimitMinutes = 15,
            QuestionGroups = new List<QuestionGroupUpsertDto>
            {
                new()
                {
                    PartNumber = 5,
                    Questions = new List<ToeicQuestionUpsertDto>
                    {
                        new()
                        {
                            QuestionNumber = 101,
                            Answers = new List<ToeicAnswerUpsertDto>
                            {
                                new() { OptionLabel = "A", AnswerText = "go", IsCorrect = true },
                                new() { OptionLabel = "B", AnswerText = "goes", IsCorrect = false }
                            }
                        }
                    }
                }
            }
        };

        var result = validator.Validate(dto);
        Assert.True(result.IsValid);
    }

    [Fact]
    public void ToeicTestUpsertDtoValidator_ShouldAllowSingleAnswer_ForFillInBlankQuestion()
    {
        var validator = new ToeicTestUpsertDtoValidator();
        var validDto = new ToeicTestUpsertDto
        {
            Title = "Grammar Fill-in-blank",
            TimeLimitMinutes = 10,
            QuestionGroups = new List<QuestionGroupUpsertDto>
            {
                new()
                {
                    PartNumber = 5,
                    Questions = new List<ToeicQuestionUpsertDto>
                    {
                        new()
                        {
                            QuestionNumber = 1,
                            QuestionType = "FillInBlank",
                            QuestionText = "She ____ to school every day.",
                            Answers = new List<ToeicAnswerUpsertDto>
                            {
                                new() { OptionLabel = "FILL", AnswerText = "goes", IsCorrect = true }
                            }
                        }
                    }
                }
            }
        };

        Assert.True(validator.Validate(validDto).IsValid);

        validDto.QuestionGroups[0].Questions[0].Answers[0].AnswerText = "   ";
        Assert.False(validator.Validate(validDto).IsValid);
    }

    [Fact]
    public void ProgressUpdateAndTestResultValidators_ShouldFail_WhenIdsAreNonPositive()
    {
        var progressValidator = new ProgressUpdateDtoValidator();
        var progressResult = progressValidator.Validate(new ProgressUpdateDto
        {
            UserId = 0,
            LessonId = -1,
            SectionId = 0
        });

        Assert.False(progressResult.IsValid);
        Assert.Equal(3, progressResult.Errors.Count);

        var testResultValidator = new TestResultDTOValidator();
        var testResult = testResultValidator.Validate(new TestResultDTO
        {
            UserId = 0,
            TestId = 0
        });

        Assert.False(testResult.IsValid);
        Assert.Equal(2, testResult.Errors.Count);
    }
}
