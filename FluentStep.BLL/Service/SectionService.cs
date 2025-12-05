using FluentStep.BLL.DTOs;
using FluentStep.BLL.IService;
using FluentStep.DAL.Data;
using FluentStep.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace FluentStep.BLL.Service
{
    public class SectionService : ISectionService
    {
        private readonly FsaDbContext _context;

        public SectionService(FsaDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<SectionResponseDto>> GetAllAsync()
        {
            return await _context.Sections
                .Select(s => new SectionResponseDto
                {
                    Id = s.Id,
                    Lesson_Id = s.Lesson_Id,
                    Title = s.Title,
                    Video_Url = s.Video_Url,
                    Theory_Content = s.Theory_Content,
                    Sort_Order = s.Sort_Order,
                    Duration = s.Duration
                })
                .ToListAsync();
        }

        public async Task<SectionResponseDto?> GetByIdAsync(int id)
        {
            return await _context.Sections
                .Where(s => s.Id == id)
                .Select(s => new SectionResponseDto
                {
                    Id = s.Id,
                    Lesson_Id = s.Lesson_Id,
                    Title = s.Title,
                    Video_Url = s.Video_Url,
                    Theory_Content = s.Theory_Content,
                    Sort_Order = s.Sort_Order,
                    Duration = s.Duration
                })
                .FirstOrDefaultAsync();
        }

        public async Task<SectionResponseDto> CreateAsync(SectionDto dto)
        {
            var section = new Section
            {
                Lesson_Id = dto.Lesson_Id,
                Title = dto.Title,
                Video_Url = dto.Video_Url,
                Theory_Content = dto.Theory_Content,
                Sort_Order = dto.Sort_Order,
                Duration = dto.Duration
            };

            _context.Sections.Add(section);
            await _context.SaveChangesAsync();

            return new SectionResponseDto
            {
                Id = section.Id,
                Lesson_Id = section.Lesson_Id,
                Title = section.Title,
                Video_Url = section.Video_Url,
                Theory_Content = section.Theory_Content,
                Sort_Order = section.Sort_Order,
                Duration = section.Duration
            };
        }

        public async Task<SectionResponseDto?> UpdateAsync(int id, SectionDto dto)
        {
            var section = await _context.Sections.FindAsync(id);
            if (section == null) throw new Exception("❌ Section không tồn tại");

            // Lấy tất cả Section thuộc cùng Lesson (trừ section đang update)
            var sectionsInLesson = await _context.Sections
                .Where(s => s.Lesson_Id == section.Lesson_Id && s.Id != id)
                .OrderBy(s => s.Sort_Order)
                .ToListAsync();

            int maxOrder = sectionsInLesson.Count + 1;

            // Validate nhập không hợp lệ
            if (dto.Sort_Order < 1 || dto.Sort_Order > maxOrder)
                throw new Exception($"❌ Sort_Order phải nằm trong khoảng từ 1 đến {maxOrder}");

            int oldOrder = section.Sort_Order;
            int newOrder = dto.Sort_Order;

            // Xử lý dịch chuyển thứ tự
            if (newOrder < oldOrder)
            {
                // Section di chuyển lên -> những section nằm giữa lùi xuống 1
                foreach (var s in sectionsInLesson)
                {
                    if (s.Sort_Order >= newOrder && s.Sort_Order < oldOrder)
                        s.Sort_Order++;
                }
            }
            else if (newOrder > oldOrder)
            {
                // Section di chuyển xuống -> những section nằm giữa đi lên 1
                foreach (var s in sectionsInLesson)
                {
                    if (s.Sort_Order <= newOrder && s.Sort_Order > oldOrder)
                        s.Sort_Order--;
                }
            }

            // Cập nhật section chính
            section.Title = dto.Title;
            section.Video_Url = dto.Video_Url;
            section.Theory_Content = dto.Theory_Content;
            section.Duration = dto.Duration;
            section.Sort_Order = newOrder;

            await _context.SaveChangesAsync();

            return new SectionResponseDto
            {
                Id = section.Id,
                Lesson_Id = section.Lesson_Id,
                Title = section.Title,
                Video_Url = section.Video_Url,
                Theory_Content = section.Theory_Content,
                Sort_Order = section.Sort_Order,
                Duration = section.Duration
            };
        }

        public async Task<IEnumerable<SectionResponseDto>> GetByLessonAsync(int lessonId)
        {
            return await _context.Sections
                .Where(s => s.Lesson_Id == lessonId)
                .OrderBy(s => s.Sort_Order)
                .Select(s => new SectionResponseDto
                {
                    Id = s.Id,
                    Lesson_Id = s.Lesson_Id,
                    Title = s.Title,
                    Video_Url = s.Video_Url,
                    Theory_Content = s.Theory_Content,
                    Sort_Order = s.Sort_Order,
                    Duration = s.Duration
                })
                .ToListAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var section = await _context.Sections.FindAsync(id);
            if (section == null) return false;

            _context.Sections.Remove(section);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
