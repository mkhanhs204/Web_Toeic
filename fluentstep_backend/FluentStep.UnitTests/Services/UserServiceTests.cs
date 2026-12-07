using FluentStep.BLL.DTOs;
using FluentStep.BLL.Service;
using FluentStep.DAL.Models;
using FluentStep.DAL.Repositories.Interfaces;
using FluentStep.Shared.Constants;
using FluentStep.Shared.Exceptions;
using Moq;

namespace FluentStep.UnitTests.Services;

public class UserServiceTests
{
    private readonly Mock<IUnitOfWork> _uowMock = new();
    private readonly Mock<IUserRepository> _usersMock = new();
    private readonly UserService _sut;

    public UserServiceTests()
    {
        _uowMock.Setup(u => u.Users).Returns(_usersMock.Object);
        _sut = new UserService(_uowMock.Object);
    }

    [Fact]
    public async Task CreateAsync_ShouldCreateUserWithHashedPasswordAndDefaultStudentRole_WhenEmailIsUnique()
    {
        User? addedUser = null;
        _usersMock.Setup(r => r.ExistsByEmailAsync("student@fluentstep.test", null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _usersMock.Setup(r => r.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .Callback<User, CancellationToken>((u, _) =>
            {
                u.Id = 10;
                addedUser = u;
            })
            .Returns(Task.CompletedTask);
        _uowMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        var result = await _sut.CreateAsync(new UserCreateDto
        {
            Full_Name = "  Nguyen Van A  ",
            Email = "  student@fluentstep.test  ",
            Password_Hash = "Secret123!",
            Role = null
        });

        Assert.NotNull(addedUser);
        Assert.Equal("Nguyen Van A", addedUser!.FullName);
        Assert.Equal("student@fluentstep.test", addedUser.Email);
        Assert.Equal(Roles.Student, addedUser.Role);
        Assert.NotEqual("Secret123!", addedUser.PasswordHash);
        Assert.True(BCrypt.Net.BCrypt.Verify("Secret123!", addedUser.PasswordHash));
        Assert.Equal(10, result.Id);
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowConflictException_WhenEmailAlreadyExists()
    {
        _usersMock.Setup(r => r.ExistsByEmailAsync("dup@fluentstep.test", null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<ConflictException>(() => _sut.CreateAsync(new UserCreateDto
        {
            Full_Name = "Dup User",
            Email = "dup@fluentstep.test",
            Password_Hash = "Secret123!"
        }));

        _usersMock.Verify(r => r.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldThrowNotFoundException_WhenUserDoesNotExist()
    {
        _usersMock.Setup(r => r.GetByIdAsync(999, true, It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _sut.GetByIdAsync(999));
    }

    [Fact]
    public async Task UpdateAsync_ShouldThrowConflictException_WhenNewEmailBelongsToAnotherUser()
    {
        var existing = new User
        {
            Id = 5,
            FullName = "Old Name",
            Email = "old@fluentstep.test",
            PasswordHash = "hashed"
        };

        _usersMock.Setup(r => r.GetByIdAsync(5, false, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existing);
        _usersMock.Setup(r => r.ExistsByEmailAsync("taken@fluentstep.test", 5, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<ConflictException>(() => _sut.UpdateAsync(5, new UserUpdate
        {
            Full_Name = "New Name",
            Email = "taken@fluentstep.test"
        }));

        _uowMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateProfileAndKeepExistingPassword_WhenPasswordIsBlank()
    {
        var existing = new User
        {
            Id = 5,
            FullName = "Old Name",
            Email = "old@fluentstep.test",
            PasswordHash = "existing-hash"
        };

        _usersMock.Setup(r => r.GetByIdAsync(5, false, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existing);
        _usersMock.Setup(r => r.ExistsByEmailAsync("new@fluentstep.test", 5, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _uowMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        var result = await _sut.UpdateAsync(5, new UserUpdate
        {
            Full_Name = "Updated Name",
            Email = "new@fluentstep.test",
            Password_Hash = "   "
        });

        Assert.Equal("Updated Name", result.Full_Name);
        Assert.Equal("new@fluentstep.test", result.Email);
        Assert.Equal("existing-hash", existing.PasswordHash);
    }

    [Fact]
    public async Task DeleteAsync_ShouldRemoveUserAndSaveChanges_WhenUserExists()
    {
        var existing = new User { Id = 7, FullName = "To Delete", Email = "del@fluentstep.test" };
        _usersMock.Setup(r => r.GetByIdAsync(7, false, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existing);
        _uowMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        await _sut.DeleteAsync(7);

        _usersMock.Verify(r => r.Remove(existing), Times.Once);
        _uowMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateProfileAsync_ShouldUpdateNameAvatarAndTargetScore()
    {
        var existing = new User
        {
            Id = 8,
            FullName = "Old Name",
            Email = "profile@fluentstep.test",
            PasswordHash = "hash",
            AuthProvider = "Local"
        };

        _usersMock.Setup(r => r.GetByIdAsync(8, false, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existing);
        _uowMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        var result = await _sut.UpdateProfileAsync(8, new UpdateProfileDto
        {
            Full_Name = "  New Profile Name  ",
            AvatarUrl = "  /uploads/avatars/me.png  ",
            TargetScore = 800
        });

        Assert.Equal("New Profile Name", result.Full_Name);
        Assert.Equal("/uploads/avatars/me.png", result.AvatarUrl);
        Assert.Equal(800, result.TargetScore);
        Assert.True(result.HasPassword);
    }

    [Fact]
    public async Task ChangePasswordAsync_ShouldThrowBadRequest_WhenCurrentPasswordIsWrong()
    {
        var existing = new User
        {
            Id = 9,
            FullName = "Local User",
            Email = "local@fluentstep.test",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Correct123!")
        };

        _usersMock.Setup(r => r.GetByIdAsync(9, false, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existing);

        await Assert.ThrowsAsync<BadRequestException>(() => _sut.ChangePasswordAsync(9, new ChangePasswordDto
        {
            CurrentPassword = "WrongPassword",
            NewPassword = "NewPassword123!",
            ConfirmPassword = "NewPassword123!"
        }));

        _uowMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ChangePasswordAsync_ShouldAllowSettingFirstPassword_ForGoogleUserWithoutPassword()
    {
        var googleUser = new User
        {
            Id = 10,
            FullName = "Google User",
            Email = "google@fluentstep.test",
            AuthProvider = "Google",
            PasswordHash = null
        };

        _usersMock.Setup(r => r.GetByIdAsync(10, false, It.IsAny<CancellationToken>()))
            .ReturnsAsync(googleUser);
        _uowMock.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        await _sut.ChangePasswordAsync(10, new ChangePasswordDto
        {
            CurrentPassword = null,
            NewPassword = "FirstPassword123!",
            ConfirmPassword = "FirstPassword123!"
        });

        Assert.NotNull(googleUser.PasswordHash);
        Assert.True(BCrypt.Net.BCrypt.Verify("FirstPassword123!", googleUser.PasswordHash));
    }
}
