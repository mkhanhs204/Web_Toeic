using FluentStep.BLL.DTOs;
using FluentStep.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FluentStep.BLL.IService
{
    public interface ILessonService
    {
        Task<IEnumerable<Lesson>> GetAllAsync();
        Task<Lesson> GetByIdAsync(int id);
        Task<Lesson> CreateAsync(LessonDtos dto);
        Task<Lesson> UpdateAsync(int id, LessonDtos dto);
        Task<bool> DeleteAsync(int id);

        // Optional: Get lessons by level
        Task<IEnumerable<Lesson>> GetByLevelAsync(int levelId);
    }
}
