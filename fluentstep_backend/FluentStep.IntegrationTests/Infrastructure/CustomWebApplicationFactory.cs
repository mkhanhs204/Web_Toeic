using System.Collections.Concurrent;
using System.Text.Json;
using FluentStep.BLL.IService;
using FluentStep.DAL.Caching;
using FluentStep.DAL.Data;
using FluentStep.DAL.Models;
using FluentStep.Shared.Constants;
using FluentStep.Shared.Enums;
using FluentStep.Shared.Exceptions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using StackExchange.Redis;

namespace FluentStep.IntegrationTests.Infrastructure;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _dbName = $"FluentStep_Integration_{Guid.NewGuid():N}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        var testSettings = new Dictionary<string, string?>
        {
            ["ConnectionStrings:DefaultConnection"] = "Server=(localdb)\\mssqllocaldb;Database=IntegrationTestDb;Trusted_Connection=True;",
            ["ConnectionStrings:Redis"] = "localhost:6379,abortConnect=false",
            ["Jwt:Key"] = "IntegrationTest_SuperSecret_JwtKey_Minimum_32_Bytes_Long!",
            ["Jwt:Issuer"] = "FluentStep.IntegrationTests",
            ["Jwt:Audience"] = "FluentStep.IntegrationTests.Client",
            ["Jwt:ExpireMinutes"] = "60",
            ["Jwt:RefreshTokenExpirationDays"] = "7",
            ["GoogleAuth:ClientId"] = "test-google-client-id.apps.googleusercontent.com"
        };

        foreach (var kvp in testSettings)
        {
            builder.UseSetting(kvp.Key, kvp.Value);
        }

        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(testSettings);
        });

        builder.ConfigureServices(services =>
        {
            var efDescriptors = services
                .Where(d => d.ServiceType == typeof(DbContextOptions<FsaDbContext>)
                    || d.ServiceType == typeof(FsaDbContext)
                    || (d.ServiceType.IsGenericType
                        && d.ServiceType.GetGenericTypeDefinition().FullName == "Microsoft.EntityFrameworkCore.Infrastructure.IDbContextOptionsConfiguration`1"))
                .ToList();

            foreach (var descriptor in efDescriptors)
            {
                services.Remove(descriptor);
            }

            services.AddDbContext<FsaDbContext>(options =>
                options.UseInMemoryDatabase(_dbName)
                       .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning)));

            services.RemoveAll<IConnectionMultiplexer>();
            services.RemoveAll<ICacheService>();
            services.AddSingleton<ICacheService, InMemoryTestCacheService>();

            services.RemoveAll<IGoogleTokenVerifier>();
            services.AddScoped<IGoogleTokenVerifier, FakeGoogleTokenVerifier>();

            using var sp = services.BuildServiceProvider();
            using var scope = sp.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<FsaDbContext>();
            db.Database.EnsureCreated();
            SeedTestData(db);
        });
    }

    private static void SeedTestData(FsaDbContext db)
    {
        if (db.Courses.Any())
            return;

        db.Users.Add(new User
        {
            FullName = "Admin Integration",
            Email = "admin@fluentstep.test",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
            Role = Roles.Admin,
            AuthProvider = "Local"
        });

        var course = new Course
        {
            Title = "Khóa học TOEIC Integration",
            Slug = "toeic-integration",
            Description = "TOEIC integration test course",
            ThumbnailUrl = "/assets/toeic.png",
            ExamType = ExamType.Toeic,
            IsPublished = true,
            Levels = new List<Level>
            {
                new()
                {
                    Title = "Chặng 1: Foundation",
                    Description = "Nền tảng TOEIC",
                    Difficulty = 1,
                    SortOrder = 1,
                    IsActive = true,
                    Lessons = new List<Lesson>
                    {
                        new()
                        {
                            Title = "Lesson 1: Present Simple",
                            SortOrder = 1,
                            Sections = new List<Section>
                            {
                                new()
                                {
                                    Title = "Video Grammar",
                                    SectionType = SectionType.Video,
                                    VideoUrl = "https://example.com/video.mp4",
                                    TheoryContent = "Sample theory",
                                    DurationSeconds = 120,
                                    SortOrder = 1
                                }
                            }
                        }
                    }
                }
            }
        };

        db.Courses.Add(course);
        db.SaveChanges();
    }
}

public sealed class InMemoryTestCacheService : ICacheService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly ConcurrentDictionary<string, (string Value, DateTimeOffset ExpiresAt)> _store = new();

    public Task<T?> GetAsync<T>(string key, CancellationToken ct = default)
    {
        if (_store.TryGetValue(key, out var entry) && entry.ExpiresAt > DateTimeOffset.UtcNow)
        {
            return Task.FromResult(JsonSerializer.Deserialize<T>(entry.Value, JsonOptions));
        }

        _store.TryRemove(key, out _);
        return Task.FromResult(default(T?));
    }

    public Task SetAsync<T>(string key, T value, TimeSpan expiry, CancellationToken ct = default)
    {
        var json = JsonSerializer.Serialize(value, JsonOptions);
        _store[key] = (json, DateTimeOffset.UtcNow.Add(expiry));
        return Task.CompletedTask;
    }

    public Task<string?> GetStringAsync(string key, CancellationToken ct = default)
    {
        if (_store.TryGetValue(key, out var entry) && entry.ExpiresAt > DateTimeOffset.UtcNow)
        {
            return Task.FromResult<string?>(entry.Value);
        }

        _store.TryRemove(key, out _);
        return Task.FromResult<string?>(null);
    }

    public Task SetStringAsync(string key, string value, TimeSpan expiry, CancellationToken ct = default)
    {
        _store[key] = (value, DateTimeOffset.UtcNow.Add(expiry));
        return Task.CompletedTask;
    }

    public Task RemoveAsync(string key, CancellationToken ct = default)
    {
        _store.TryRemove(key, out _);
        return Task.CompletedTask;
    }

    public Task RemoveByPrefixAsync(string prefix, CancellationToken ct = default)
    {
        foreach (var key in _store.Keys.Where(k => k.StartsWith(prefix, StringComparison.Ordinal)).ToList())
        {
            _store.TryRemove(key, out _);
        }
        return Task.CompletedTask;
    }
}

public sealed class FakeGoogleTokenVerifier : IGoogleTokenVerifier
{
    public Task<GoogleUserPayload> VerifyIdTokenAsync(string idToken, CancellationToken ct = default)
    {
        if (idToken == "valid-google-token")
        {
            return Task.FromResult(new GoogleUserPayload(
                "google-uid-integration-001",
                "google.user@fluentstep.test",
                "Google Integration User",
                "https://example.com/avatar.png"));
        }

        throw new UnauthorizedException("Invalid Google ID token.");
    }
}
