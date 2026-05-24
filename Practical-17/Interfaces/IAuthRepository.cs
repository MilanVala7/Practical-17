namespace Practical_17.Interfaces;

public interface IAuthRepository
{
    Task<AuthResponseDto?> RegisterAsync(RegisterDto dto);
    Task<AuthResponseDto?> LoginAsync(LoginDto dto);
    Task<bool> EmailExistsAsync(string email);
}
