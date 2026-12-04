using FluentStep.BLL.IService;
using FluentStep.BLL.Service;
using FluentStep.BLL.Validators;
using FluentStep.DAL.Caching;
using FluentStep.DAL.Data;
using FluentStep.DAL.Repositories.Implementations;
using FluentStep.DAL.Repositories.Interfaces;
using FluentStep.Filters;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;

namespace FluentStep.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddControllers(options =>
        {
            options.Filters.Add<ValidationFilter>();
        });

        services.AddEndpointsApiExplorer();

        services.AddDbContext<FsaDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly("FluentStep.DAL")
            ));

        services.AddValidatorsFromAssemblyContaining<RegisterRequestValidator>();

        // Repositories & Unit of Work
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ICourseRepository, CourseRepository>();
        services.AddScoped<ILevelRepository, LevelRepository>();
        services.AddScoped<ILessonRepository, LessonRepository>();
        services.AddScoped<ISectionRepository, SectionRepository>();
        services.AddScoped<ILessonVocabularyRepository, LessonVocabularyRepository>();
        services.AddScoped<ITestRepository, TestRepository>();
        services.AddScoped<ITestResultRepository, TestResultRepository>();
        services.AddScoped<IUserLevelRepository, UserLevelRepository>();
        services.AddScoped<IUserProgressRepository, UserProgressRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Redis Cache (Singleton)
        var redisConnectionString = configuration.GetConnectionString("Redis");
        var redisOptions = ConfigurationOptions.Parse(
            string.IsNullOrWhiteSpace(redisConnectionString)
                ? "localhost:6379,abortConnect=false"
                : redisConnectionString);
        redisOptions.AbortOnConnectFail = false;

        services.AddSingleton<IConnectionMultiplexer>(_ => ConnectionMultiplexer.Connect(redisOptions));
        services.AddSingleton<ICacheService, RedisCacheService>();

        // Business Services
        services.AddScoped<IGoogleTokenVerifier, GoogleTokenVerifier>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<ILevelService, LevelService>();
        services.AddScoped<ICourseService, CourseService>();
        services.AddScoped<IStatsService, StatsService>();
        services.AddScoped<ITestService, TestService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ILessonService, LessonService>();
        services.AddScoped<ISectionService, SectionService>();
        services.AddScoped<ILessonBundleService, LessonBundleService>();
        services.AddScoped<ITestResultService, TestResultService>();
        services.AddScoped<IUserProgressService, UserProgressService>();
        services.AddScoped<SendData>();

        services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy =>
            {
                policy.WithOrigins("http://localhost:4200")
                      .AllowAnyHeader()
                      .AllowAnyMethod();
            });
        });

        return services;
    }
}
