using FluentStep.DAL.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging.Abstractions;

namespace FluentStep.IntegrationTests.Endpoints;

public class SeedDataIntegrationTests
{
    [Fact]
    public async Task SeedSampleSectionsAsync_ShouldSeed8ModulesAnd91LessonsIdempotently_OnEmptyDatabase()
    {
        var options = new DbContextOptionsBuilder<FsaDbContext>()
            .UseInMemoryDatabase($"SeedDataTest_{Guid.NewGuid():N}")
            .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;

        await using var db = new FsaDbContext(options);
        var seeder = new SendData(db, NullLogger<SendData>.Instance);

        bool firstRunChanged = await seeder.SeedSampleSectionsAsync();

        Assert.True(firstRunChanged);
        Assert.Equal(4, await db.Users.CountAsync());
        Assert.Equal(1, await db.Courses.CountAsync());
        Assert.Equal(8, await db.Levels.CountAsync());
        Assert.Equal(91, await db.Lessons.CountAsync());
        Assert.Equal(162, await db.Sections.CountAsync());
        Assert.Equal(56, await db.Sections.CountAsync(s => !string.IsNullOrEmpty(s.VideoUrl)));
        Assert.Equal(16, await db.Tests.CountAsync()); // 15 modular outline tests + 1 sample Mini Test 01
        Assert.Equal(5, await db.LessonVocabularies.CountAsync());

        // Second startup run must skip cleanly without duplicating anything
        bool secondRunChanged = await seeder.SeedSampleSectionsAsync();
        Assert.False(secondRunChanged);
        Assert.Equal(8, await db.Levels.CountAsync());
        Assert.Equal(91, await db.Lessons.CountAsync());
        Assert.Equal(162, await db.Sections.CountAsync());
        Assert.Equal(56, await db.Sections.CountAsync(s => !string.IsNullOrEmpty(s.VideoUrl)));
        Assert.Equal(16, await db.Tests.CountAsync());
    }
}
