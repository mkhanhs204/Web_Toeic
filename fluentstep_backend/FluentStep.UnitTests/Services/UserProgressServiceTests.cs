using FluentStep.BLL.DTOs;
using FluentStep.BLL.Service;
using FluentStep.DAL.Models;
using FluentStep.DAL.Repositories.Interfaces;
using FluentStep.Shared.Exceptions;
using Moq;

namespace FluentStep.UnitTests.Services;

public class UserProgressServiceTests
{
    private readonly Mock<IUnitOfWork> _uowMock = new();
    private readonly Mock<IUserProgressRepository> _progressMock = new();
    private readonly UserProgressService _sut;

    public UserProgressServiceTests()
    {
        _uowMock.Setup(u => u.UserProgresses).Returns(_progressMock.Object);
        _sut = new UserProgressService(_uowMock.Object);
    }

    [Fact]
    public async Task UpdateProgressAsync_ShouldAutoCompleteAt100_WhenProgressReaches80Percent()
    {
        _progressMock.Setup(r => r.GetByUserAndSectionAsync(2, 5, false, It.IsAny<CancellationToken>()))
            .ReturnsAsync((UserSectionProgress?)null);

        UserSectionProgress? inserted = null;
        _progressMock.Setup(r => r.AddAsync(It.IsAny<UserSectionProgress>(), It.IsAny<CancellationToken>()))
            .Callback<UserSectionProgress, CancellationToken>((p, _) => inserted = p)
            .Returns(Task.CompletedTask);

        var result = await _sut.UpdateProgressAsync(new ProgressUpdateDto
        {
            UserId = 2,
            CourseId = 1,
            LevelId = 1,
            LessonId = 3,
            SectionId = 5,
            ProgressPercent = 82,
            PlaybackPosition = "00:02:30"
        });

        Assert.NotNull(inserted);
        Assert.True(inserted!.IsCompleted);
        Assert.Equal(100m, inserted.ProgressPercent);
        Assert.Equal(150, inserted.PlaybackPositionSeconds);
        Assert.NotNull(inserted.CompletedAt);

        Assert.True(result.IsCompleted);
        Assert.Equal(1, result.CourseId);
        Assert.Equal(3, result.LessonId);
        _uowMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateProgressAsync_ShouldUpdateExistingRecordWithoutCompleting_WhenUnder80Percent()
    {
        var existing = new UserSectionProgress
        {
            UserId = 2,
            SectionId = 5,
            IsCompleted = false,
            ProgressPercent = 20m,
            PlaybackPositionSeconds = 30
        };

        _progressMock.Setup(r => r.GetByUserAndSectionAsync(2, 5, false, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existing);

        var result = await _sut.UpdateProgressAsync(new ProgressUpdateDto
        {
            UserId = 2,
            SectionId = 5,
            ProgressPercent = 55,
            PlaybackPosition = "95"
        });

        Assert.False(existing.IsCompleted);
        Assert.Equal(55m, existing.ProgressPercent);
        Assert.Equal(95, existing.PlaybackPositionSeconds);
        Assert.False(result.IsCompleted);
    }

    [Fact]
    public async Task CompleteSectionAsync_ShouldThrowNotFoundException_WhenProgressRecordMissing()
    {
        _progressMock.Setup(r => r.GetByUserAndSectionAsync(2, 999, false, It.IsAny<CancellationToken>()))
            .ReturnsAsync((UserSectionProgress?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _sut.CompleteSectionAsync(2, 999));
    }
}
