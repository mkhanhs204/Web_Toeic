using FluentStep.BLL.DTOs;
using FluentStep.BLL.IService;
using FluentStep.DAL.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FluentStep.BLL.Service
{
    public class UserProgressService : IUserProgressService
    {
        private readonly FsaDbContext _context;

        public UserProgressService(FsaDbContext context)
        {
            _context = context;
        }

        public async Task<UserProgress> UpdateProgressAsync(ProgressUpdateDto dto)
        {
            // Tìm record theo UserId và SectionId (theo primary key mới của database)
            var record = await _context.UserProgresses
                .FirstOrDefaultAsync(x =>
                    x.User_Id == dto.UserId &&
                    x.Section_Id == dto.SectionId);

            if (record == null)
            {
                // Tạo record mới cho section này
                record = new UserProgress
                {
                    User_Id = dto.UserId,
                    Course_Id = dto.CourseId,
                    Level_Id = dto.LevelId,
                    Lesson_Id = dto.LessonId,
                    Section_Id = dto.SectionId,

                    Is_Completed = false,
                    Progress_Percent = dto.ProgressPercent ?? 0,
                    Playback_Position = dto.GetPlaybackPositionAsTimeSpan(),

                    Started_At = DateTime.UtcNow,
                    Last_Updated = DateTime.UtcNow,
                    Completed_At = null
                };

                _context.UserProgresses.Add(record);
            }
            else
            {
                // Cập nhật record hiện có
                // Cập nhật thông tin lesson/level/course nếu cần
                if (dto.LessonId > 0) record.Lesson_Id = dto.LessonId;
                if (dto.CourseId > 0) record.Course_Id = dto.CourseId;
                if (dto.LevelId.HasValue) record.Level_Id = dto.LevelId;

                // Luôn cập nhật progress và playback position
                if (dto.ProgressPercent.HasValue)
                {
                    record.Progress_Percent = dto.ProgressPercent.Value;

                    // Tự động đánh dấu completed nếu >= 80%
                    if (dto.ProgressPercent.Value >= 80 && !record.Is_Completed)
                    {
                        record.Is_Completed = true;
                        record.Completed_At = DateTime.UtcNow;
                    }
                }

                var playbackTimeSpan = dto.GetPlaybackPositionAsTimeSpan();
                if (playbackTimeSpan.HasValue)
                {
                    record.Playback_Position = playbackTimeSpan.Value;
                }

                // Nếu explicitly set completed
                if (dto.IsCompleted && !record.Is_Completed)
                {
                    record.Is_Completed = true;
                    record.Completed_At = DateTime.UtcNow;
                    record.Progress_Percent = 100;
                }

                record.Last_Updated = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
            return record;
        }



        public async Task<bool> CompleteSectionAsync(int userId, int sectionId)
        {
            // Tìm record theo primary key (User_Id, Section_Id)
            var record = await _context.UserProgresses
                .FirstOrDefaultAsync(x =>
                    x.User_Id == userId &&
                    x.Section_Id == sectionId);

            if (record == null)
                return false;

            record.Is_Completed = true;
            record.Completed_At = DateTime.UtcNow;
            record.Progress_Percent = 100;
            record.Last_Updated = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }



        public async Task<CourseProgressDto> GetCourseProgressAsync(int userId, int courseId)
        {
            var totalSections = await _context.Sections
                .Where(s => s.Lesson.Level.Course_Id == courseId)
                .CountAsync();

            var completedSections = await _context.UserProgresses
                .Where(x => x.User_Id == userId &&
                            x.Course_Id == courseId &&
                            x.Is_Completed)
                .CountAsync();

            double percent = totalSections == 0
                ? 0
                : completedSections * 100.0 / totalSections;

            return new CourseProgressDto
            {
                CourseId = courseId,
                ProgressPercent = percent,
                Details = await _context.UserProgresses
                    .Where(x => x.User_Id == userId && x.Course_Id == courseId)
                    .ToListAsync()
            };
        }

        public async Task<List<UserProgress>> GetLessonProgressAsync(int userId, int lessonId)
        {
            return await _context.UserProgresses
                .Where(x => x.User_Id == userId && x.Lesson_Id == lessonId)
                .ToListAsync();
        }

        public async Task<UserProgress?> GetSectionProgressAsync(int userId, int sectionId)
        {
            // Tìm record theo primary key (User_Id, Section_Id)
            return await _context.UserProgresses
                .FirstOrDefaultAsync(x =>
                    x.User_Id == userId &&
                    x.Section_Id == sectionId);
        }
    }

}
