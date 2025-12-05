using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentStep.BLL.DTOs;
using FluentStep.DAL.Models;

namespace FluentStep.BLL.IService
{
    public interface ILevelService
    {
        Task<IEnumerable<Level>> GetAllAsync();
        Task<Level> GetByIdAsync(int id);
        Task<Level> CreateAsync(LevelCreateDto dto);
        Task<Level> UpdateAsync(int id, LevelUpdateDto dto);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<Level>> GetByCourseAsync(int courseId);
        Task<bool> RestoreAsync(int id);
    }
}
