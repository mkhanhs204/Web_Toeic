using FluentStep.BLL.DTOs;

namespace FluentStep.BLL.IService;

public interface IUserService
{
    Task<List<UserResponseDto>> GetAllAsync(CancellationToken ct = default);
    Task<UserResponseDto> GetByIdAsync(int id, CancellationToken ct = default);
    Task<UserResponseDto> CreateAsync(UserCreateDto dto, CancellationToken ct = default);
    Task<UserResponseDto> UpdateAsync(int id, UserUpdate dto, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
    Task<ProfileResponseDto> GetProfileAsync(int userId, CancellationToken ct = default);
    Task<ProfileResponseDto> UpdateProfileAsync(int userId, UpdateProfileDto dto, CancellationToken ct = default);
    Task ChangePasswordAsync(int userId, ChangePasswordDto dto, CancellationToken ct = default);
}
