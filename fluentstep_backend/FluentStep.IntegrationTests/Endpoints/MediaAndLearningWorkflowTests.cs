using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using FluentStep.BLL.DTOs;
using FluentStep.IntegrationTests.Infrastructure;
using FluentStep.Shared.Common;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using static FluentStep.BLL.DTOs.AuthRequest;

namespace FluentStep.IntegrationTests.Endpoints;

public class MediaAndLearningWorkflowTests : IClassFixture<CustomWebApplicationFactory>
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public MediaAndLearningWorkflowTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    private async Task<AuthResponse> RegisterStudentAsync()
    {
        var email = $"student_{Guid.NewGuid():N}@fluentstep.test";
        var res = await _client.PostAsJsonAsync("/api/auth/register", new RegisterRequest
        {
            Full_Name = "Integration Student",
            Email = email,
            Password = "Password123!"
        });
        res.EnsureSuccessStatusCode();
        var payload = await res.Content.ReadFromJsonAsync<ApiResponse<AuthResponse>>(JsonOptions);
        return payload!.Data!;
    }

    private async Task<AuthResponse> LoginAdminAsync()
    {
        var res = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest
        {
            Email = "admin@fluentstep.test",
            Password = "Admin@123"
        });
        res.EnsureSuccessStatusCode();
        var payload = await res.Content.ReadFromJsonAsync<ApiResponse<AuthResponse>>(JsonOptions);
        return payload!.Data!;
    }

    private static MultipartFormDataContent CreateFileContent(string fileName, string content)
    {
        var form = new MultipartFormDataContent();
        var bytes = Encoding.UTF8.GetBytes(content);
        var fileContent = new ByteArrayContent(bytes);
        fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse("application/octet-stream");
        form.Add(fileContent, "file", fileName);
        return form;
    }

    [Fact]
    public async Task MediaUpload_ShouldReturn401_WhenUnauthenticated()
    {
        using var form = CreateFileContent("sample.pdf", "%PDF-1.4");
        var res = await _client.PostAsync("/api/media/upload?category=documents", form);

        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
    }

    [Fact]
    public async Task MediaUpload_ShouldReturn403_WhenAuthenticatedAsStudent()
    {
        var student = await RegisterStudentAsync();
        using var req = new HttpRequestMessage(HttpMethod.Post, "/api/media/upload?category=documents");
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", student.Token);
        req.Content = CreateFileContent("sample.pdf", "%PDF-1.4");

        var res = await _client.SendAsync(req);

        Assert.Equal(HttpStatusCode.Forbidden, res.StatusCode);
    }

    [Fact]
    public async Task MediaUpload_ShouldReturn400_WhenAdminUploadsUnsupportedExtension()
    {
        var admin = await LoginAdminAsync();
        using var req = new HttpRequestMessage(HttpMethod.Post, "/api/media/upload?category=documents");
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", admin.Token);
        req.Content = CreateFileContent("malware.exe", "MZ");

        var res = await _client.SendAsync(req);

        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
    }

    [Fact]
    public async Task MediaUpload_ShouldSucceed_WhenAdminUploadsValidPdf()
    {
        var admin = await LoginAdminAsync();
        using var req = new HttpRequestMessage(HttpMethod.Post, "/api/media/upload?category=documents");
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", admin.Token);
        req.Content = CreateFileContent("lesson-notes.pdf", "%PDF-1.4 mock content");

        var res = await _client.SendAsync(req);

        Assert.Equal(HttpStatusCode.OK, res.StatusCode);
        var payload = await res.Content.ReadFromJsonAsync<ApiResponse<JsonElement>>(JsonOptions);
        Assert.NotNull(payload);
        Assert.True(payload!.Success);
        var relativePath = payload.Data.GetProperty("relativePath").GetString();
        Assert.StartsWith("/uploads/documents/", relativePath);
        Assert.EndsWith(".pdf", relativePath);

        // Clean up uploaded test file so running tests does not dirty the workspace
        var env = _factory.Services.GetRequiredService<IWebHostEnvironment>();
        var webRoot = string.IsNullOrWhiteSpace(env.WebRootPath)
            ? Path.Combine(env.ContentRootPath, "wwwroot")
            : env.WebRootPath;
        var savedFile = Path.Combine(webRoot, relativePath!.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
        if (File.Exists(savedFile))
        {
            File.Delete(savedFile);
        }
    }

    private HttpRequestMessage CreateAuthorizedRequest(HttpMethod method, string url, string token, object? body = null)
    {
        var req = new HttpRequestMessage(method, url);
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        if (body != null)
        {
            req.Content = JsonContent.Create(body);
        }
        return req;
    }

    [Fact]
    public async Task AdminEndpoints_ShouldReturn403_WhenCalledByStudent_And200_WhenCalledByAdmin()
    {
        var student = await RegisterStudentAsync();
        var admin = await LoginAdminAsync();

        // Student must be blocked (403 Forbidden) on admin endpoints
        using var studentUsersReq = CreateAuthorizedRequest(HttpMethod.Get, "/api/users", student.Token);
        var studentUsersRes = await _client.SendAsync(studentUsersReq);
        Assert.Equal(HttpStatusCode.Forbidden, studentUsersRes.StatusCode);

        using var studentStatsReq = CreateAuthorizedRequest(HttpMethod.Get, "/api/stats/dashboard", student.Token);
        var studentStatsRes = await _client.SendAsync(studentStatsReq);
        Assert.Equal(HttpStatusCode.Forbidden, studentStatsRes.StatusCode);

        using var studentCreateCourseReq = CreateAuthorizedRequest(HttpMethod.Post, "/api/course", student.Token, new CourseDTOs
        {
            Title = "Unauthorized Course"
        });
        var studentCreateCourseRes = await _client.SendAsync(studentCreateCourseReq);
        Assert.Equal(HttpStatusCode.Forbidden, studentCreateCourseRes.StatusCode);

        // Admin must succeed (200 OK)
        using var adminStatsReq = CreateAuthorizedRequest(HttpMethod.Get, "/api/stats/dashboard", admin.Token);
        var adminStatsRes = await _client.SendAsync(adminStatsReq);
        Assert.Equal(HttpStatusCode.OK, adminStatsRes.StatusCode);

        using var adminUsersReq = CreateAuthorizedRequest(HttpMethod.Get, "/api/users", admin.Token);
        var adminUsersRes = await _client.SendAsync(adminUsersReq);
        Assert.Equal(HttpStatusCode.OK, adminUsersRes.StatusCode);
    }

    [Fact]
    public async Task LearningEndpoints_ShouldReturn401_WhenUnauthenticated()
    {
        var progressRes = await _client.PostAsJsonAsync("/api/userprogress/update", new ProgressUpdateDto
        {
            UserId = 1,
            CourseId = 1,
            LevelId = 1,
            LessonId = 1,
            SectionId = 1,
            ProgressPercent = 50
        });
        Assert.Equal(HttpStatusCode.Unauthorized, progressRes.StatusCode);

        var submitRes = await _client.PostAsJsonAsync("/api/testresults/submit-test-result", new TestResultDTO
        {
            UserId = 1,
            TestId = 1
        });
        Assert.Equal(HttpStatusCode.Unauthorized, submitRes.StatusCode);
    }

    [Fact]
    public async Task UserProgress_ShouldAutoCompleteSection_WhenProgressReaches80Percent()
    {
        var student = await RegisterStudentAsync();

        using var updateReq = CreateAuthorizedRequest(HttpMethod.Post, "/api/userprogress/update", student.Token, new ProgressUpdateDto
        {
            UserId = student.Id,
            CourseId = 1,
            LevelId = 1,
            LessonId = 1,
            SectionId = 1,
            ProgressPercent = 85,
            IsCompleted = false
        });
        var updateRes = await _client.SendAsync(updateReq);

        Assert.Equal(HttpStatusCode.OK, updateRes.StatusCode);
        var updatePayload = await updateRes.Content.ReadFromJsonAsync<ApiResponse<UserProgressResponseDto>>(JsonOptions);
        Assert.True(updatePayload!.Success);
        Assert.True(updatePayload.Data!.IsCompleted);

        using var courseProgressReq = CreateAuthorizedRequest(HttpMethod.Get, $"/api/userprogress/{student.Id}/course/1", student.Token);
        var courseProgressRes = await _client.SendAsync(courseProgressReq);
        Assert.Equal(HttpStatusCode.OK, courseProgressRes.StatusCode);
        var courseProgressPayload = await courseProgressRes.Content.ReadFromJsonAsync<ApiResponse<CourseProgressDto>>(JsonOptions);
        Assert.True(courseProgressPayload!.Success);
        Assert.True(courseProgressPayload.Data!.ProgressPercent > 0);
        Assert.Contains(courseProgressPayload.Data.Details, d => d.SectionId == 1 && d.IsCompleted);
    }

    [Fact]
    public async Task CreateToeicTestAndSubmitResult_ShouldGradeAndPersistScore()
    {
        var admin = await LoginAdminAsync();
        var student = await RegisterStudentAsync();

        // 1. Admin creates TOEIC test
        using var createReq = CreateAuthorizedRequest(HttpMethod.Post, "/api/test/toeic", admin.Token, new ToeicTestUpsertDto
        {
            CourseId = 1,
            LevelId = 1,
            LessonId = 1,
            Title = "Integration TOEIC Part 5",
            TimeLimitMinutes = 15,
            PassScore = 50,
            IsPublished = true,
            QuestionGroups = new List<QuestionGroupUpsertDto>
            {
                new()
                {
                    PartNumber = 5,
                    Skill = "Reading",
                    Title = "Part 5 Grammar",
                    SortOrder = 1,
                    Questions = new List<ToeicQuestionUpsertDto>
                    {
                        new()
                        {
                            QuestionNumber = 101,
                            QuestionType = "SingleChoice",
                            QuestionText = "She ____ to work every day.",
                            Answers = new List<ToeicAnswerUpsertDto>
                            {
                                new() { OptionLabel = "A", AnswerText = "goes", IsCorrect = true },
                                new() { OptionLabel = "B", AnswerText = "go", IsCorrect = false }
                            }
                        }
                    }
                }
            }
        });
        var createRes = await _client.SendAsync(createReq);

        Assert.Equal(HttpStatusCode.OK, createRes.StatusCode);
        var createdPayload = await createRes.Content.ReadFromJsonAsync<ApiResponse<TestDetailDto>>(JsonOptions);
        var testId = createdPayload!.Data!.Id;

        // 2. Fetch TOEIC view to get generated questionId & answerId
        var viewRes = await _client.GetAsync($"/api/test/{testId}/toeic");
        Assert.Equal(HttpStatusCode.OK, viewRes.StatusCode);
        var viewPayload = await viewRes.Content.ReadFromJsonAsync<ApiResponse<ToeicTestViewDto>>(JsonOptions);
        var question = viewPayload!.Data!.QuestionGroups[0].Questions[0];
        var correctAnswerId = question.Answers.First(a => a.AnswerText == "goes").Id;

        // 3. Student submits test result
        using var submitReq = CreateAuthorizedRequest(HttpMethod.Post, "/api/testresults/submit-test-result", student.Token, new TestResultDTO
        {
            UserId = student.Id,
            TestId = testId,
            Answers = new List<AnswerDTO>
            {
                new() { QuestionId = question.Id, AnswerId = correctAnswerId }
            }
        });
        var submitRes = await _client.SendAsync(submitReq);

        Assert.Equal(HttpStatusCode.OK, submitRes.StatusCode);
        var submitPayload = await submitRes.Content.ReadFromJsonAsync<ApiResponse<JsonElement>>(JsonOptions);
        var testResultId = submitPayload!.Data.GetProperty("testResultId").GetInt32();

        // 4. Verify persisted score
        using var resultReq = CreateAuthorizedRequest(HttpMethod.Get, $"/api/testresults/{testResultId}", student.Token);
        var resultRes = await _client.SendAsync(resultReq);
        Assert.Equal(HttpStatusCode.OK, resultRes.StatusCode);
        var resultPayload = await resultRes.Content.ReadFromJsonAsync<ApiResponse<TestResultDTO>>(JsonOptions);
        Assert.Equal(1, resultPayload!.Data!.TotalQuestions);
        Assert.Equal(1, resultPayload.Data.CorrectCount);
        Assert.Equal(495, resultPayload.Data.ReadingScore);
        Assert.Equal(495, resultPayload.Data.Score);
    }

    [Fact]
    public async Task Profile_ShouldManageProfileAndChangePassword_ForAuthenticatedUser()
    {
        var unauthRes = await _client.GetAsync("/api/profile/me");
        Assert.Equal(HttpStatusCode.Unauthorized, unauthRes.StatusCode);

        var student = await RegisterStudentAsync();

        // Update profile
        using var updateReq = CreateAuthorizedRequest(HttpMethod.Put, "/api/profile/me", student.Token, new UpdateProfileDto
        {
            Full_Name = "Updated Student Name",
            AvatarUrl = "/uploads/avatars/custom.png",
            TargetScore = 780
        });
        var updateRes = await _client.SendAsync(updateReq);
        Assert.Equal(HttpStatusCode.OK, updateRes.StatusCode);

        var updatePayload = await updateRes.Content.ReadFromJsonAsync<ApiResponse<ProfileResponseDto>>(JsonOptions);
        Assert.Equal("Updated Student Name", updatePayload!.Data!.Full_Name);
        Assert.Equal("/uploads/avatars/custom.png", updatePayload.Data.AvatarUrl);
        Assert.Equal(780, updatePayload.Data.TargetScore);

        // Wrong current password must return 400
        using var badPwdReq = CreateAuthorizedRequest(HttpMethod.Put, "/api/profile/change-password", student.Token, new ChangePasswordDto
        {
            CurrentPassword = "WrongPassword!",
            NewPassword = "NewPassword123!",
            ConfirmPassword = "NewPassword123!"
        });
        var badPwdRes = await _client.SendAsync(badPwdReq);
        Assert.Equal(HttpStatusCode.BadRequest, badPwdRes.StatusCode);

        // Valid password change
        using var goodPwdReq = CreateAuthorizedRequest(HttpMethod.Put, "/api/profile/change-password", student.Token, new ChangePasswordDto
        {
            CurrentPassword = "Password123!",
            NewPassword = "NewPassword123!",
            ConfirmPassword = "NewPassword123!"
        });
        var goodPwdRes = await _client.SendAsync(goodPwdReq);
        Assert.Equal(HttpStatusCode.OK, goodPwdRes.StatusCode);

        // Login with new password must succeed
        var loginRes = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest
        {
            Email = student.Email,
            Password = "NewPassword123!"
        });
        Assert.Equal(HttpStatusCode.OK, loginRes.StatusCode);
    }

    [Fact]
    public async Task MixedChoiceAndFillInBlankTest_ShouldCreateGradeAndReturnTextAnswers()
    {
        var admin = await LoginAdminAsync();
        var student = await RegisterStudentAsync();

        using var createReq = CreateAuthorizedRequest(HttpMethod.Post, "/api/test/toeic", admin.Token, new ToeicTestUpsertDto
        {
            CourseId = 1,
            LevelId = 1,
            LessonId = 1,
            Title = "Mixed Choice + FillInBlank Practice",
            TimeLimitMinutes = 15,
            IsPublished = true,
            QuestionGroups = new List<QuestionGroupUpsertDto>
            {
                new()
                {
                    PartNumber = 5,
                    Skill = "Reading",
                    Title = "Grammar Mixed",
                    SortOrder = 1,
                    Questions = new List<ToeicQuestionUpsertDto>
                    {
                        new()
                        {
                            QuestionNumber = 1,
                            QuestionType = "SingleChoice",
                            QuestionText = "He ____ here yesterday.",
                            Answers = new List<ToeicAnswerUpsertDto>
                            {
                                new() { OptionLabel = "A", AnswerText = "was", IsCorrect = true },
                                new() { OptionLabel = "B", AnswerText = "is", IsCorrect = false }
                            }
                        },
                        new()
                        {
                            QuestionNumber = 2,
                            QuestionType = "FillInBlank",
                            QuestionText = "They ____ English every day.",
                            Answers = new List<ToeicAnswerUpsertDto>
                            {
                                new() { OptionLabel = "FILL", AnswerText = "study|learn", IsCorrect = true }
                            }
                        }
                    }
                }
            }
        });
        var createRes = await _client.SendAsync(createReq);
        Assert.Equal(HttpStatusCode.OK, createRes.StatusCode);
        var created = await createRes.Content.ReadFromJsonAsync<ApiResponse<TestDetailDto>>(JsonOptions);
        var testId = created!.Data!.Id;

        var viewRes = await _client.GetAsync($"/api/test/{testId}/toeic");
        Assert.Equal(HttpStatusCode.OK, viewRes.StatusCode);
        var view = await viewRes.Content.ReadFromJsonAsync<ApiResponse<ToeicTestViewDto>>(JsonOptions);
        var questions = view!.Data!.QuestionGroups[0].Questions;
        var qChoice = questions.First(q => q.QuestionType == "SingleChoice");
        var qFill = questions.First(q => q.QuestionType == "FillInBlank");
        var choiceAnsId = qChoice.Answers.First(a => a.AnswerText == "was").Id;

        using var submitReq = CreateAuthorizedRequest(HttpMethod.Post, "/api/testresults/submit-test-result", student.Token, new TestResultDTO
        {
            UserId = student.Id,
            TestId = testId,
            Answers = new List<AnswerDTO>
            {
                new() { QuestionId = qChoice.Id, AnswerId = choiceAnsId },
                new() { QuestionId = qFill.Id, AnswerId = null, TextAnswer = "STUDY" }
            }
        });
        var submitRes = await _client.SendAsync(submitReq);
        Assert.Equal(HttpStatusCode.OK, submitRes.StatusCode);
        var submitPayload = await submitRes.Content.ReadFromJsonAsync<ApiResponse<JsonElement>>(JsonOptions);
        var resultId = submitPayload!.Data.GetProperty("testResultId").GetInt32();

        using var getResultReq = CreateAuthorizedRequest(HttpMethod.Get, $"/api/testresults/{resultId}", student.Token);
        var getResultRes = await _client.SendAsync(getResultReq);
        Assert.Equal(HttpStatusCode.OK, getResultRes.StatusCode);
        var resultPayload = await getResultRes.Content.ReadFromJsonAsync<ApiResponse<TestResultDTO>>(JsonOptions);
        Assert.Equal(2, resultPayload!.Data!.TotalQuestions);
        Assert.Equal(2, resultPayload.Data.CorrectCount);
        Assert.Contains(resultPayload.Data.Answers, a => a.QuestionId == qFill.Id && a.TextAnswer == "STUDY");
    }
}
