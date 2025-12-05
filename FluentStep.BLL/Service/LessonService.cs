using FluentStep.BLL.DTOs;
using FluentStep.BLL.IService;
using FluentStep.DAL.Data;
using FluentStep.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FluentStep.BLL.Service
{
    public class LessonService : ILessonService
    {
        private readonly FsaDbContext _context;

        public LessonService(FsaDbContext context)
        {
            _context = context;
        }

        // Get all lessons
        public async Task<IEnumerable<Lesson>> GetAllAsync()
        {
            return await _context.Lessons.ToListAsync();
        }

        // Get lesson by Id
        public async Task<Lesson> GetByIdAsync(int id)
        {
            return await _context.Lessons.FindAsync(id);
        }

        // Create new lesson
        public async Task<Lesson> CreateAsync(LessonDtos dto)
        {
            var lesson = new Lesson
            {
                Title = dto.Title,
                Level_Id = dto.Level_Id,
                Sort_Order = dto.Sort_Order
            };

            _context.Lessons.Add(lesson);
            await _context.SaveChangesAsync();
            return lesson;
        }

        // Update lesson
        public async Task<Lesson> UpdateAsync(int id, LessonDtos dto)
        {
            var lesson = await _context.Lessons.FindAsync(id);
            if (lesson == null) throw new Exception("Lesson không tồn tại");

            // Lấy tất cả lesson trong cùng level, trừ lesson hiện tại, sắp xếp theo Sort_Order
            var lessonsInLevel = await _context.Lessons
                .Where(l => l.Level_Id == dto.Level_Id && l.Id != id)
                .OrderBy(l => l.Sort_Order)
                .ToListAsync();

            int maxSortOrder = lessonsInLevel.Count + 1; // max = số lesson hiện tại + 1
            int minSortOrder = 1;

            // Kiểm tra hợp lệ
            if (dto.Sort_Order < minSortOrder || dto.Sort_Order > maxSortOrder)
                throw new Exception($"Sort_Order phải nằm trong khoảng {minSortOrder} đến {maxSortOrder}");

            int newSortOrder = dto.Sort_Order;

            // Dịch các lesson khác trong level để chừa chỗ cho lesson hiện tại
            if (lesson.Sort_Order > 0) // lesson đã tồn tại
            {
                if (newSortOrder < lesson.Sort_Order)
                {
                    // Di chuyển lên: tăng Sort_Order của các lesson nằm giữa new và old
                    foreach (var l in lessonsInLevel)
                    {
                        if (l.Sort_Order >= newSortOrder && l.Sort_Order < lesson.Sort_Order)
                            l.Sort_Order++;
                    }
                }
                else if (newSortOrder > lesson.Sort_Order)
                {
                    // Di chuyển xuống: giảm Sort_Order của các lesson nằm giữa old và new
                    foreach (var l in lessonsInLevel)
                    {
                        if (l.Sort_Order <= newSortOrder && l.Sort_Order > lesson.Sort_Order)
                            l.Sort_Order--;
                    }
                }
                // Nếu bằng nhau -> không đổi
            }
            else
            {
                // Lesson mới chưa có Sort_Order
                foreach (var l in lessonsInLevel)
                {
                    if (l.Sort_Order >= newSortOrder)
                        l.Sort_Order++;
                }
            }

            // Cập nhật lesson hiện tại
            lesson.Title = dto.Title;
            lesson.Level_Id = dto.Level_Id;
            lesson.Sort_Order = newSortOrder;

            await _context.SaveChangesAsync();
            return lesson;
        }


        // Delete lesson
        public async Task<bool> DeleteAsync(int id)
        {
            var lesson = await _context.Lessons.FindAsync(id);
            if (lesson == null) return false;

            _context.Lessons.Remove(lesson);
            await _context.SaveChangesAsync();
            return true;
        }

        // Get lessons by level
        public async Task<IEnumerable<Lesson>> GetByLevelAsync(int levelId)
        {
            return await _context.Lessons
                .Where(l => l.Level_Id == levelId)
                .ToListAsync();
        }
    }
}
