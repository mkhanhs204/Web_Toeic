using FluentStep.BLL.Service;
using FluentStep.DAL.Repositories.Interfaces;
using Moq;

namespace FluentStep.UnitTests.Services;

public class StatsServiceTests
{
    [Fact]
    public async Task GetDashboardStatsAsync_ShouldAggregateAllRepositoryCounts()
    {
        var uowMock = new Mock<IUnitOfWork>();
        var coursesMock = new Mock<ICourseRepository>();
        var lessonsMock = new Mock<ILessonRepository>();
        var usersMock = new Mock<IUserRepository>();
        var testsMock = new Mock<ITestRepository>();

        coursesMock.Setup(r => r.CountAsync(It.IsAny<CancellationToken>())).ReturnsAsync(3);
        lessonsMock.Setup(r => r.CountAsync(It.IsAny<CancellationToken>())).ReturnsAsync(24);
        usersMock.Setup(r => r.CountNonAdminUsersAsync(It.IsAny<CancellationToken>())).ReturnsAsync(15);
        testsMock.Setup(r => r.CountAsync(It.IsAny<CancellationToken>())).ReturnsAsync(8);

        uowMock.Setup(u => u.Courses).Returns(coursesMock.Object);
        uowMock.Setup(u => u.Lessons).Returns(lessonsMock.Object);
        uowMock.Setup(u => u.Users).Returns(usersMock.Object);
        uowMock.Setup(u => u.Tests).Returns(testsMock.Object);

        var sut = new StatsService(uowMock.Object);
        var stats = await sut.GetDashboardStatsAsync();

        Assert.Equal(3, stats.TotalCourses);
        Assert.Equal(24, stats.TotalLessons);
        Assert.Equal(15, stats.TotalUsers);
        Assert.Equal(8, stats.TotalTest);
    }
}
