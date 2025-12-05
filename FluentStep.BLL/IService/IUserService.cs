using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentStep.BLL.DTOs;
using FluentStep.BLL.Service;
using FluentStep.DAL.Models;

namespace FluentStep.BLL.IService
{
    public interface IUserService
    {
        Task<List<User>> GetAllAsync();
        Task<User?> GetByIdAsync(int id);
        Task<User> CreateAsync(User user);
        Task<User?> UpdateAsync(int id, UserUpdate user);
        Task<bool> DeleteAsync(int id);
        
    }
}
