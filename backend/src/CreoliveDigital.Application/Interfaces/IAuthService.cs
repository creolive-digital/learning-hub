using CreoliveDigital.Application.DTOs.Auth;

namespace CreoliveDigital.Application.Interfaces;

public interface IAuthService
{
    Task<(bool Success, string Message, IEnumerable<(string Field, string Error)> Errors)> RegisterAsync(RegisterDto dto);
    Task<(bool Success, AuthResponseDto? Response, string Message)> LoginAsync(LoginDto dto);
    Task<(bool Success, string Message)> VerifyEmailAsync(string userId, string token);
    Task<(bool Success, string Message)> ResendVerificationEmailAsync(string email);
    Task<(bool Success, AuthResponseDto? Response)> RefreshTokenAsync(string refreshToken);
    Task RevokeRefreshTokenAsync(string refreshToken);
    Task<(bool Success, string Message)> ForgotPasswordAsync(string email);
    Task<(bool Success, string Message)> ResetPasswordAsync(ResetPasswordDto dto);
}
