using FluentStep.BLL.DTOs;
using FluentStep.BLL.IService;
using FluentStep.BLL.Mappings;
using FluentStep.DAL.Models;
using FluentStep.DAL.Repositories.Interfaces;
using FluentStep.Shared.Constants;
using FluentStep.Shared.Exceptions;

namespace FluentStep.BLL.Service;

public class UserService : IUserService
{
    private readonly IUnitOfWork _unitOfWork;

    public UserService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<UserResponseDto>> GetAllAsync(CancellationToken ct = default)
    {
        var users = await _unitOfWork.Users.GetAllAsync(ct);
        return users.Select(u => u.ToResponseDto()).ToList();
    }

    public async Task<UserResponseDto> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(id, asNoTracking: true, ct: ct)
            ?? throw new NotFoundException($"Không tìm thấy người dùng với ID {id}.");

        return user.ToResponseDto();
    }

    public async Task<UserResponseDto> CreateAsync(UserCreateDto dto, CancellationToken ct = default)
    {
        var normalizedEmail = dto.Email.Trim();

        if (await _unitOfWork.Users.ExistsByEmailAsync(normalizedEmail, ct: ct))
        {
            throw new ConflictException("Email đã tồn tại.");
        }

        var user = new User
        {
            FullName = dto.Full_Name.Trim(),
            Email = normalizedEmail,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password_Hash),
            AuthProvider = "Local",
            Role = string.IsNullOrWhiteSpace(dto.Role) ? Roles.Student : dto.Role.Trim().ToLowerInvariant()
        };

        await _unitOfWork.Users.AddAsync(user, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return user.ToResponseDto();
    }

    public async Task<UserResponseDto> UpdateAsync(int id, UserUpdate dto, CancellationToken ct = default)
    {
        var existingUser = await _unitOfWork.Users.GetByIdAsync(id, asNoTracking: false, ct: ct)
            ?? throw new NotFoundException($"Không tìm thấy người dùng với ID {id}.");

        var normalizedEmail = dto.Email.Trim();
        if (await _unitOfWork.Users.ExistsByEmailAsync(normalizedEmail, excludeUserId: id, ct: ct))
        {
            throw new ConflictException("Email đã tồn tại.");
        }

        if (!string.IsNullOrWhiteSpace(dto.Password_Hash))
        {
            existingUser.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password_Hash);
        }

        existingUser.FullName = dto.Full_Name.Trim();
        existingUser.Email = normalizedEmail;

        await _unitOfWork.SaveChangesAsync(ct);
        return existingUser.ToResponseDto();
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(id, asNoTracking: false, ct: ct)
            ?? throw new NotFoundException($"Không tìm thấy người dùng với ID {id}.");

        _unitOfWork.Users.Remove(user);
        await _unitOfWork.SaveChangesAsync(ct);
    }

    public async Task<ProfileResponseDto> GetProfileAsync(int userId, CancellationToken ct = default)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId, asNoTracking: true, ct: ct)
            ?? throw new NotFoundException($"Không tìm thấy người dùng với ID {userId}.");

        return user.ToProfileDto();
    }

    public async Task<ProfileResponseDto> UpdateProfileAsync(int userId, UpdateProfileDto dto, CancellationToken ct = default)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId, asNoTracking: false, ct: ct)
            ?? throw new NotFoundException($"Không tìm thấy người dùng với ID {userId}.");

        user.FullName = dto.Full_Name.Trim();
        user.AvatarUrl = string.IsNullOrWhiteSpace(dto.AvatarUrl) ? null : dto.AvatarUrl.Trim();
        user.TargetScore = dto.TargetScore;

        await _unitOfWork.SaveChangesAsync(ct);
        return user.ToProfileDto();
    }

    public async Task ChangePasswordAsync(int userId, ChangePasswordDto dto, CancellationToken ct = default)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId, asNoTracking: false, ct: ct)
            ?? throw new NotFoundException($"Không tìm thấy người dùng với ID {userId}.");

        if (!string.IsNullOrWhiteSpace(user.PasswordHash))
        {
            if (string.IsNullOrWhiteSpace(dto.CurrentPassword) ||
                !BCrypt.Net.BCrypt.Verify(dto.CurrentPassword, user.PasswordHash))
            {
                throw new BadRequestException("Mật khẩu hiện tại không chính xác.");
            }
        }

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
        await _unitOfWork.SaveChangesAsync(ct);
    }
}
