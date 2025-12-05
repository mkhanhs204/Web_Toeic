using FluentStep.BLL.DTOs;
using FluentStep.DAL.Models;

namespace FluentStep.BLL.IService
{
    public interface ISectionService
    {
        Task<IEnumerable<SectionResponseDto>> GetAllAsync();
        Task<SectionResponseDto?> GetByIdAsync(int id);
        Task<SectionResponseDto> CreateAsync(SectionDto dto);
        Task<IEnumerable<SectionResponseDto>> GetByLessonAsync(int lessonId);
        Task<SectionResponseDto?> UpdateAsync(int id, SectionDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
