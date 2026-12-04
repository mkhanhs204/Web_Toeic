namespace FluentStep.BLL.DTOs
{
    public class UserUpdate
    {
        public string Full_Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Password_Hash { get; set; }
    }

    public class UserCreateDto
    {
        public string Full_Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password_Hash { get; set; } = string.Empty;
        public string? Role { get; set; }
    }

    public class UserResponseDto
    {
        public int Id { get; set; }
        public string Full_Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
