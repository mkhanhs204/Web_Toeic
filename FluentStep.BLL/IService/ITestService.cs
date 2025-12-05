using FluentStep.BLL.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FluentStep.BLL.IService
{
    public interface ITestService
    {
        Task<TestDetailDto?> GetByIdAsync(int id);
        Task<List<TestDetailDto>> GetByLessonAsync(int lessonId);
        Task<List<TestDetailDto>> GetByLevelAsync(int levelId);
        Task<TestDetailDto> UpdateAsync(int id, TestUploadDto dto);
        Task DeleteAsync(int id); // hoặc soft delete => set IsActive = false

        // Phân tích kết quả 1 bài test
        
        Task<List<TestDetailDto>> GetAllAsync();

        // Lấy tất cả bài kiểm tra
        Task<List<TestDetailDto>> GetByCourseAsync(int courseId);

        // API mới để upload bài kiểm tra kèm theo câu hỏi và câu trả lời
        Task<TestDetailDto> UploadTestAsync(TestUploadDto testUploadDto, int courseId, int levelId, int lessonId);
    }


}
