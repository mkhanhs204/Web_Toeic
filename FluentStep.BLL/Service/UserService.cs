using FluentStep.BLL.DTOs;
using FluentStep.BLL.IService;
using FluentStep.BLL.Validate;
using FluentStep.DAL.Data;
using FluentStep.DAL.Models;
using Microsoft.EntityFrameworkCore;


namespace FluentStep.BLL.Service
{
    public class UserService : IUserService
    {
        private readonly FsaDbContext _context;

        public UserService(FsaDbContext context)
        {
            _context = context;
        }

        public async Task<List<User>> GetAllAsync()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await _context.Users.FindAsync(id);
        }

        public async Task<User> CreateAsync(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<User?> UpdateAsync(int id, UserUpdate user)
        {
            var existingUser = await _context.Users.FindAsync(id);
            if (existingUser == null) return null;

            // Validate email
            if (!Validator.IsValidEmail(user.Email))
                throw new ArgumentException("Email không hợp lệ!");

            // Check email đã tồn tại ở user khác
            if (await _context.Users.AnyAsync(u => u.Email == user.Email && u.Id != id))
                throw new Exception("Email đã tồn tại");

            // Update password nếu người dùng nhập
            if (!string.IsNullOrEmpty(user.Password_Hash))
            {
                if (!Validator.IsValidPassword(user.Password_Hash))
                    throw new ArgumentException("Password phải từ 6 đến 32 ký tự và không chứa ký tự đặc biệt!");

                // Hash trước khi lưu
                existingUser.Password_Hash = BCrypt.Net.BCrypt.HashPassword(user.Password_Hash);
            }
          

            // Update các trường khác
            existingUser.Full_Name = user.Full_Name;
            existingUser.Email = user.Email;

            await _context.SaveChangesAsync();
            return existingUser;
        }



        public async Task<bool> DeleteAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return false;

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return true;
        }

        

    }
}
