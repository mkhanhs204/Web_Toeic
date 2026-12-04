namespace FluentStep.DAL.Repositories.Interfaces;

public interface IUnitOfWork : IDisposable, IAsyncDisposable
{
    IUserRepository Users { get; }
    ICourseRepository Courses { get; }
    ILevelRepository Levels { get; }
    ILessonRepository Lessons { get; }
    ISectionRepository Sections { get; }
    ILessonVocabularyRepository LessonVocabularies { get; }
    ITestRepository Tests { get; }
    ITestResultRepository TestResults { get; }
    IUserLevelRepository UserLevels { get; }
    IUserProgressRepository UserProgresses { get; }

    Task<int> SaveChangesAsync(CancellationToken ct = default);
    Task BeginTransactionAsync(CancellationToken ct = default);
    Task CommitTransactionAsync(CancellationToken ct = default);
    Task RollbackTransactionAsync(CancellationToken ct = default);
}
