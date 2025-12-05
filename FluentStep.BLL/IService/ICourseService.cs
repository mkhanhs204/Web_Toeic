using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentStep.BLL.DTOs;
using FluentStep.DAL.Models;

namespace FluentStep.BLL.IService
{
    public interface ICourseService
    {
        Task<IEnumerable<Course>> GetAllAsync();
        Task<Course> GetByIdAsync(int id);
        Task<Course> CreateAsync(CourseDTOs dto);
        Task<Course> UpdateAsync(int id, CourseDTOs dto);
        Task<bool> DeleteAsync(int id);
    }
}
