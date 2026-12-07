using System.Security.Claims;
using FluentStep.BLL.DTOs;
using FluentStep.BLL.IService;
using FluentStep.Shared.Common;
using FluentStep.Shared.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FluentStep.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProfileController : ControllerBase
{
    private readonly IUserService _userService;

    public ProfileController(IUserService userService)
    {
        _userService = userService;
    }

    private int GetCurrentUserId()
    {
        var rawId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(rawId, out var userId) || userId <= 0)
        {
            throw new UnauthorizedException("Không xác định được danh tính người dùng từ token.");
        }
        return userId;
    }

    [HttpGet("me")]
    public async Task<ActionResult<ApiResponse<ProfileResponseDto>>> GetMyProfile(CancellationToken ct)
    {
        var profile = await _userService.GetProfileAsync(GetCurrentUserId(), ct);
        return Ok(ApiResponse<ProfileResponseDto>.Ok(profile));
    }

    [HttpPut("me")]
    public async Task<ActionResult<ApiResponse<ProfileResponseDto>>> UpdateMyProfile(
        [FromBody] UpdateProfileDto dto,
        CancellationToken ct)
    {
        var updated = await _userService.UpdateProfileAsync(GetCurrentUserId(), dto, ct);
        return Ok(ApiResponse<ProfileResponseDto>.Ok(updated, "Cập nhật hồ sơ thành công."));
    }

    [HttpPut("change-password")]
    public async Task<ActionResult<ApiResponse<object>>> ChangePassword(
        [FromBody] ChangePasswordDto dto,
        CancellationToken ct)
    {
        await _userService.ChangePasswordAsync(GetCurrentUserId(), dto, ct);
        return Ok(ApiResponse<object>.Ok(
            new { message = "Đổi mật khẩu thành công." },
            "Đổi mật khẩu thành công."));
    }
}
