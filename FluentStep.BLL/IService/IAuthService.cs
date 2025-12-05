
using static FluentStep.BLL.DTOs.AuthRequest;

namespace FluentStep.BLL.IService
{
    public interface IAuthService
    {
        Task<AuthResponse> RegisterAsync(RegisterRequest request);
        Task<AuthResponse?> LoginAsync(LoginRequest request);
    }
}

