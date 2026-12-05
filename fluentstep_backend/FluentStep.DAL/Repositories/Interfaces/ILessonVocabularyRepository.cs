using FluentStep.DAL.Models;

namespace FluentStep.DAL.Repositories.Interfaces;

public interface ILessonVocabularyRepository
{
    Task<List<LessonVocabulary>> GetByLessonAsync(int lessonId, CancellationToken ct = default);
    Task<LessonVocabulary?> GetByIdAsync(int id, bool asNoTracking = true, CancellationToken ct = default);
    Task AddAsync(LessonVocabulary vocabulary, CancellationToken ct = default);
    Task AddRangeAsync(IEnumerable<LessonVocabulary> vocabularies, CancellationToken ct = default);
    void Remove(LessonVocabulary vocabulary);
}
