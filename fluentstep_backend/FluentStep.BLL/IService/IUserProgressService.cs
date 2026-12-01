using FluentStep.BLL.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace FluentStep.BLL.IService
{
    public interface IUserProgressService
    {
        Task<UserProgress> UpdateProgressAsync(ProgressUpdateDto dto);
        Task<bool> CompleteSectionAsync(int userId, int sectionId);
        Task<CourseProgressDto> GetCourseProgressAsync(int userId, int courseId);
        Task<List<UserProgress>> GetLessonProgressAsync(int userId, int lessonId);
        Task<UserProgress?> GetSectionProgressAsync(int userId, int sectionId);
    }
}
