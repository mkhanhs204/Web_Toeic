using FluentStep.BLL.DTOs;
using FluentStep.BLL.Service;
using FluentStep.DAL.Caching;
using FluentStep.DAL.Models;
using FluentStep.DAL.Repositories.Interfaces;
using FluentStep.Shared.Constants;
using Moq;

namespace FluentStep.UnitTests.Services;

public class CourseServiceTests
{
    private readonly Mock<IUnitOfWork> _uowMock = new();
    private readonly Mock<ICourseRepository> _coursesMock = new();
    private readonly Mock<ICacheService> _cacheMock = new();
    private readonly CourseService _sut;

    public CourseServiceTests()
    {
        _uowMock.Setup(u => u.Courses).Returns(_coursesMock.Object);
        _sut = new CourseService(_uowMock.Object, _cacheMock.Object);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnCachedCoursesWithoutHittingDatabase_OnCacheHit()
    {
        var cachedCourses = new List<CourseResponseDto>
        {
            new() { Id = 1, Title = "Cached TOEIC" }
        };

        _cacheMock.Setup(c => c.GetAsync<List<CourseResponseDto>>(CacheKeys.CoursesAll, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cachedCourses);

        var result = (await _sut.GetAllAsync()).ToList();

        Assert.Single(result);
        Assert.Equal("Cached TOEIC", result[0].Title);
        _coursesMock.Verify(r => r.GetAllAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetAllAsync_ShouldQueryRepositoryAndPopulateCache_OnCacheMiss()
    {
        _cacheMock.Setup(c => c.GetAsync<List<CourseResponseDto>>(CacheKeys.CoursesAll, It.IsAny<CancellationToken>()))
            .ReturnsAsync((List<CourseResponseDto>?)null);

        _coursesMock.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Course>
            {
                new() { Id = 1, Title = "DB TOEIC", Description = "Desc", ThumbnailUrl = "thumb.png" }
            });

        var result = (await _sut.GetAllAsync()).ToList();

        Assert.Single(result);
        Assert.Equal("DB TOEIC", result[0].Title);
        _cacheMock.Verify(c => c.SetAsync(
            CacheKeys.CoursesAll,
            It.Is<List<CourseResponseDto>>(l => l.Count == 1),
            It.IsAny<TimeSpan>(),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_ShouldSaveCourseAndInvalidateCourseCaches()
    {
        await _sut.CreateAsync(new CourseDTOs
        {
            Title = "New IELTS",
            Description = "IELTS track",
            Thumbnail = "ielts.png"
        });

        _coursesMock.Verify(r => r.AddAsync(It.IsAny<Course>(), It.IsAny<CancellationToken>()), Times.Once);
        _uowMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        _cacheMock.Verify(c => c.RemoveByPrefixAsync("courses:", It.IsAny<CancellationToken>()), Times.Once);
    }
}
