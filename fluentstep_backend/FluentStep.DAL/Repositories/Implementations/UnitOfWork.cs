using FluentStep.DAL.Data;
using FluentStep.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore.Storage;

namespace FluentStep.DAL.Repositories.Implementations;

public class UnitOfWork : IUnitOfWork
{
    private readonly FsaDbContext _context;
    private IDbContextTransaction? _currentTransaction;

    public UnitOfWork(
        FsaDbContext context,
        IUserRepository users,
        ICourseRepository courses,
        ILevelRepository levels,
        ILessonRepository lessons,
        ISectionRepository sections,
        ILessonVocabularyRepository lessonVocabularies,
        ITestRepository tests,
        ITestResultRepository testResults,
        IUserLevelRepository userLevels,
        IUserProgressRepository userProgresses)
    {
        _context = context;
        Users = users;
        Courses = courses;
        Levels = levels;
        Lessons = lessons;
        Sections = sections;
        LessonVocabularies = lessonVocabularies;
        Tests = tests;
        TestResults = testResults;
        UserLevels = userLevels;
        UserProgresses = userProgresses;
    }

    public IUserRepository Users { get; }
    public ICourseRepository Courses { get; }
    public ILevelRepository Levels { get; }
    public ILessonRepository Lessons { get; }
    public ISectionRepository Sections { get; }
    public ILessonVocabularyRepository LessonVocabularies { get; }
    public ITestRepository Tests { get; }
    public ITestResultRepository TestResults { get; }
    public IUserLevelRepository UserLevels { get; }
    public IUserProgressRepository UserProgresses { get; }

    public Task<int> SaveChangesAsync(CancellationToken ct = default)
        => _context.SaveChangesAsync(ct);

    public async Task BeginTransactionAsync(CancellationToken ct = default)
    {
        if (_currentTransaction is not null)
            return;

        _currentTransaction = await _context.Database.BeginTransactionAsync(ct);
    }

    public async Task CommitTransactionAsync(CancellationToken ct = default)
    {
        if (_currentTransaction is null)
            return;

        await _currentTransaction.CommitAsync(ct);
        await _currentTransaction.DisposeAsync();
        _currentTransaction = null;
    }

    public async Task RollbackTransactionAsync(CancellationToken ct = default)
    {
        if (_currentTransaction is null)
            return;

        await _currentTransaction.RollbackAsync(ct);
        await _currentTransaction.DisposeAsync();
        _currentTransaction = null;
    }

    public void Dispose()
    {
        _currentTransaction?.Dispose();
        _context.Dispose();
    }

    public async ValueTask DisposeAsync()
    {
        if (_currentTransaction is not null)
            await _currentTransaction.DisposeAsync();

        await _context.DisposeAsync();
    }
}
