using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentStep.BLL.DTOs;
using FluentStep.BLL.IService;
using FluentStep.DAL.Data;
using FluentStep.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace FluentStep.BLL.Service
{
    public class LevelService : ILevelService
    {
        private readonly FsaDbContext _context;

        public LevelService(FsaDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Level>> GetAllAsync()
        {
            return await _context.Levels.ToListAsync();
        }

        public async Task<Level> GetByIdAsync(int id)
        {
            return await _context.Levels.FindAsync(id);
        }

        public async Task<Level> CreateAsync(LevelCreateDto dto)
        {
            // Lấy giá trị Sort_Order lớn nhất hiện tại của course
            var maxSortOrder = await _context.Levels
                .Where(l => l.Course_Id == dto.Course_Id)
                .MaxAsync(l => (int?)l.Sort_Order) ?? 0;

            var level = new Level
            {
                Course_Id = dto.Course_Id,
                Title = dto.Title,
                Description = dto.Description,
                Difficulty = dto.Difficulty,
                Price = dto.Price,
                Sort_Order = maxSortOrder + 1, // tự động tăng
                Is_Active = true
            };

            _context.Levels.Add(level);
            await _context.SaveChangesAsync();
            return level;
        }

        public async Task<Level> UpdateAsync(int id, LevelUpdateDto dto)
        {
            var level = await _context.Levels.FindAsync(id);
            if (level == null) throw new Exception("Level không tồn tại");

            // Lấy tất cả level cùng course, sắp xếp theo Sort_Order, trừ level hiện tại
            var levelsInCourse = await _context.Levels
                .Where(l => l.Course_Id == level.Course_Id && l.Id != id)
                .OrderBy(l => l.Sort_Order)
                .ToListAsync();

            int maxSortOrder = levelsInCourse.Count + 1;
            int minSortOrder = 1;

            // Kiểm tra hợp lệ
            if (dto.Sort_Order < minSortOrder || dto.Sort_Order > maxSortOrder)
                throw new Exception($"Sort_Order phải nằm trong khoảng {minSortOrder} đến {maxSortOrder}");

            int newSortOrder = dto.Sort_Order;

            // Dịch các level để chèn level hiện tại
            if (newSortOrder < level.Sort_Order)
            {
                // Di chuyển lên
                foreach (var l in levelsInCourse)
                {
                    if (l.Sort_Order >= newSortOrder && l.Sort_Order < level.Sort_Order)
                    {
                        l.Sort_Order++;
                    }
                }
            }
            else if (newSortOrder > level.Sort_Order)
            {
                // Di chuyển xuống
                foreach (var l in levelsInCourse)
                {
                    if (l.Sort_Order <= newSortOrder && l.Sort_Order > level.Sort_Order)
                    {
                        l.Sort_Order--;
                    }
                }
            }

            // Cập nhật level hiện tại
            level.Title = dto.Title;
            level.Description = dto.Description;
            level.Difficulty = dto.Difficulty;
            level.Price = dto.Price;
            level.Sort_Order = newSortOrder;

            await _context.SaveChangesAsync();
            return level;
        }



        public async Task<bool> DeleteAsync(int id)
        {
            var level = await _context.Levels.FindAsync(id);
            if (level == null) return false;

            if (level.Sort_Order <= 3)
                throw new Exception("Không thể ẩn Level mặc định (Sort_Order 1, 2, 3)!");

            // Thay vì xóa, set Is_Active = false
            level.Is_Active = false;
            _context.Levels.Update(level);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<Level>> GetByCourseAsync(int courseId)
        {
            return await _context.Levels
                                 .Where(l => l.Course_Id == courseId)
                                 .ToListAsync();
        }

        public async Task<bool> RestoreAsync(int id)
        {
            var level = await _context.Levels.FindAsync(id);
            if (level == null) return false;

            level.Is_Active = true;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
