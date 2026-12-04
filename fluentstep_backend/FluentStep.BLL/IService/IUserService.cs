using FluentStep.BLL.DTOs;

namespace FluentStep.BLL.IService;

public interface IUserService
{
    Task<List<UserResponseDto>> GetAllAsync(CancellationToken ct = default);
    Task<UserResponseDto> GetByIdAsync(int id, CancellationToken ct = default);
    Task<UserResponseDto> CreateAsync(UserCreateDto dto, CancellationToken ct = default);
    Task<UserResponseDto> UpdateAsync(int id, UserUpdate dto, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}
