using FluentStep.BLL.DTOs;
using FluentStep.BLL.IService;
using FluentStep.BLL.Mappings;
using FluentStep.DAL.Models;
using FluentStep.DAL.Repositories.Interfaces;
using FluentStep.Shared.Exceptions;

namespace FluentStep.BLL.Service;

public class UserProgressService : IUserProgressService
{
    private readonly IUnitOfWork _unitOfWork;

    public UserProgressService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<UserProgressResponseDto> UpdateProgressAsync(ProgressUpdateDto dto, CancellationToken ct = default)
    {
        var record = await _unitOfWork.UserProgresses.GetByUserAndSectionAsync(
            dto.UserId,
            dto.SectionId,
            asNoTracking: false,
            ct: ct);

        int playbackSeconds = (int)(dto.GetPlaybackPositionAsTimeSpan()?.TotalSeconds ?? 0);

        if (record == null)
        {
            bool completed = dto.IsCompleted || (dto.ProgressPercent ?? 0) >= 80;
            record = new UserSectionProgress
            {
                UserId = dto.UserId,
                SectionId = dto.SectionId,
                IsCompleted = completed,
                ProgressPercent = (decimal)(completed ? 100 : (dto.ProgressPercent ?? 0)),
                PlaybackPositionSeconds = playbackSeconds,
                LastAccessedAt = DateTime.UtcNow,
                CompletedAt = completed ? DateTime.UtcNow : null
            };

            await _unitOfWork.UserProgresses.AddAsync(record, ct);
        }
        else
        {
            if (dto.ProgressPercent.HasValue)
            {
                record.ProgressPercent = (decimal)dto.ProgressPercent.Value;

                if (dto.ProgressPercent.Value >= 80 && !record.IsCompleted)
                {
                    record.IsCompleted = true;
                    record.CompletedAt = DateTime.UtcNow;
                }
            }

            if (playbackSeconds > 0)
            {
                record.PlaybackPositionSeconds = playbackSeconds;
            }

            if (dto.IsCompleted && !record.IsCompleted)
            {
                record.IsCompleted = true;
                record.CompletedAt = DateTime.UtcNow;
                record.ProgressPercent = 100;
            }

            record.LastAccessedAt = DateTime.UtcNow;
        }

        await _unitOfWork.SaveChangesAsync(ct);

        var response = record.ToResponseDto();
        response.CourseId = dto.CourseId;
        response.LevelId = dto.LevelId;
        response.LessonId = dto.LessonId;
        return response;
    }

    public async Task CompleteSectionAsync(int userId, int sectionId, CancellationToken ct = default)
    {
        var record = await _unitOfWork.UserProgresses.GetByUserAndSectionAsync(
            userId,
            sectionId,
            asNoTracking: false,
            ct: ct)
            ?? throw new NotFoundException("Progress record not found.");

        record.IsCompleted = true;
        record.CompletedAt = DateTime.UtcNow;
        record.ProgressPercent = 100;
        record.LastAccessedAt = DateTime.UtcNow;

        await _unitOfWork.SaveChangesAsync(ct);
    }

    public async Task<CourseProgressDto> GetCourseProgressAsync(int userId, int courseId, CancellationToken ct = default)
    {
        var totalSections = await _unitOfWork.Sections.CountByCourseAsync(courseId, ct);
        var completedSections = await _unitOfWork.UserProgresses.CountCompletedByCourseAsync(userId, courseId, ct);
        var details = await _unitOfWork.UserProgresses.GetByUserAndCourseAsync(userId, courseId, ct);

        double percent = totalSections == 0 ? 0 : completedSections * 100.0 / totalSections;

        return new CourseProgressDto
        {
            CourseId = courseId,
            ProgressPercent = percent,
            Details = details.Select(d => d.ToResponseDto()).ToList()
        };
    }

    public async Task<List<UserProgressResponseDto>> GetLessonProgressAsync(int userId, int lessonId, CancellationToken ct = default)
    {
        var items = await _unitOfWork.UserProgresses.GetByUserAndLessonAsync(userId, lessonId, ct);
        return items.Select(i => i.ToResponseDto()).ToList();
    }

    public async Task<UserProgressResponseDto> GetSectionProgressAsync(int userId, int sectionId, CancellationToken ct = default)
    {
        var item = await _unitOfWork.UserProgresses.GetByUserAndSectionAsync(
            userId,
            sectionId,
            asNoTracking: true,
            ct: ct)
            ?? throw new NotFoundException("Progress not found.");

        return item.ToResponseDto();
    }
}
