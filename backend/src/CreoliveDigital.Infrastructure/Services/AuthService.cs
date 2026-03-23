using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using CreoliveDigital.Application.DTOs.Auth;
using CreoliveDigital.Application.Interfaces;
using CreoliveDigital.Domain.Entities;
using CreoliveDigital.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace CreoliveDigital.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<AppUser> _userManager;
    private readonly AppDbContext _db;
    private readonly IEmailService _emailService;
    private readonly IConfiguration _config;

    public AuthService(
        UserManager<AppUser> userManager,
        AppDbContext db,
        IEmailService emailService,
        IConfiguration config)
    {
        _userManager = userManager;
        _db = db;
        _emailService = emailService;
        _config = config;
    }

    public async Task<(bool Success, string Message, IEnumerable<(string Field, string Error)> Errors)> RegisterAsync(RegisterDto dto)
    {
        var existing = await _userManager.FindByEmailAsync(dto.Email);
        if (existing != null)
        {
            return (false, "Validation failed.", [("email", "An account with this email already exists.")]);
        }

        var nameParts = dto.FullName.Trim().Split(' ', 2);
        var user = new AppUser
        {
            UserName = dto.Email,
            Email = dto.Email,
            FirstName = nameParts[0],
            LastName = nameParts.Length > 1 ? nameParts[1] : string.Empty,
            IsEmailVerified = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(e => ("password", e.Description));
            return (false, "Validation failed.", errors);
        }

        await _userManager.AddToRoleAsync(user, "RegisteredUser");

        var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
        var encodedToken = Uri.EscapeDataString(token);
        var frontendUrl = _config["Frontend:BaseUrl"] ?? "http://localhost:4200";
        var verifyLink = $"{frontendUrl}/auth/verify-email?userId={user.Id}&token={encodedToken}";

        await _emailService.SendAsync(
            user.Email!,
            "Verify your Creolive Digital account",
            $"<p>Welcome to Creolive Digital!</p><p>Click the link below to verify your email:</p><p><a href=\"{verifyLink}\">Verify Email</a></p>");

        return (true, "Registration successful. Please check your email to verify your account.", []);
    }

    public async Task<(bool Success, AuthResponseDto? Response, string Message)> LoginAsync(LoginDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null || !await _userManager.CheckPasswordAsync(user, dto.Password))
            return (false, null, "Invalid email or password.");

        if (!await _userManager.IsEmailConfirmedAsync(user))
            return (false, null, "Please verify your email before logging in.");

        var roles = await _userManager.GetRolesAsync(user);
        var accessToken = GenerateJwtToken(user, roles);
        var refreshToken = GenerateRefreshToken();

        // Store refresh token
        await _userManager.SetAuthenticationTokenAsync(user, "RefreshToken", "RefreshToken", refreshToken);

        var response = new AuthResponseDto
        {
            AccessToken = accessToken,
            ExpiresIn = 3600,
            User = new UserDto
            {
                Id = user.Id,
                Email = user.Email!,
                FullName = $"{user.FirstName} {user.LastName}".Trim(),
                AvatarUrl = user.AvatarUrl,
                Role = roles.FirstOrDefault() ?? "RegisteredUser",
                PreferredLanguage = user.PreferredLanguage.ToString(),
                IsEmailVerified = user.IsEmailVerified,
            }
        };

        return (true, response, "Login successful.");
    }

    public async Task<(bool Success, string Message)> VerifyEmailAsync(string userId, string token)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return (false, "Invalid verification link.");

        var decodedToken = Uri.UnescapeDataString(token);
        var result = await _userManager.ConfirmEmailAsync(user, decodedToken);
        if (!result.Succeeded) return (false, "Verification link is invalid or has expired.");

        user.IsEmailVerified = true;
        user.UpdatedAt = DateTime.UtcNow;
        await _userManager.UpdateAsync(user);

        return (true, "Email verified successfully. You can now log in.");
    }

    public async Task<(bool Success, string Message)> ResendVerificationEmailAsync(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null) return (true, "If that email exists, a verification link has been sent.");

        if (await _userManager.IsEmailConfirmedAsync(user))
            return (false, "This email is already verified.");

        var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
        var encodedToken = Uri.EscapeDataString(token);
        var frontendUrl = _config["Frontend:BaseUrl"] ?? "http://localhost:4200";
        var verifyLink = $"{frontendUrl}/auth/verify-email?userId={user.Id}&token={encodedToken}";

        await _emailService.SendAsync(
            user.Email!,
            "Verify your Creolive Digital account",
            $"<p>Click the link below to verify your email:</p><p><a href=\"{verifyLink}\">Verify Email</a></p>");

        return (true, "Verification email sent.");
    }

    public async Task<(bool Success, AuthResponseDto? Response)> RefreshTokenAsync(string refreshToken)
    {
        // Find user by refresh token
        var users = _userManager.Users.ToList();
        AppUser? targetUser = null;
        foreach (var u in users)
        {
            var stored = await _userManager.GetAuthenticationTokenAsync(u, "RefreshToken", "RefreshToken");
            if (stored == refreshToken) { targetUser = u; break; }
        }

        if (targetUser == null) return (false, null);

        var roles = await _userManager.GetRolesAsync(targetUser);
        var accessToken = GenerateJwtToken(targetUser, roles);
        var newRefreshToken = GenerateRefreshToken();
        await _userManager.SetAuthenticationTokenAsync(targetUser, "RefreshToken", "RefreshToken", newRefreshToken);

        var response = new AuthResponseDto
        {
            AccessToken = accessToken,
            ExpiresIn = 3600,
            User = new UserDto
            {
                Id = targetUser.Id,
                Email = targetUser.Email!,
                FullName = $"{targetUser.FirstName} {targetUser.LastName}".Trim(),
                AvatarUrl = targetUser.AvatarUrl,
                Role = roles.FirstOrDefault() ?? "RegisteredUser",
                PreferredLanguage = targetUser.PreferredLanguage.ToString(),
                IsEmailVerified = targetUser.IsEmailVerified,
            }
        };

        return (true, response);
    }

    public async Task RevokeRefreshTokenAsync(string refreshToken)
    {
        var users = _userManager.Users.ToList();
        foreach (var u in users)
        {
            var stored = await _userManager.GetAuthenticationTokenAsync(u, "RefreshToken", "RefreshToken");
            if (stored == refreshToken)
            {
                await _userManager.RemoveAuthenticationTokenAsync(u, "RefreshToken", "RefreshToken");
                break;
            }
        }
    }

    public async Task<(bool Success, string Message)> ForgotPasswordAsync(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        // Always return success to prevent email enumeration
        if (user == null) return (true, "If that email exists, a password reset link has been sent.");

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var encodedToken = Uri.EscapeDataString(token);
        var frontendUrl = _config["Frontend:BaseUrl"] ?? "http://localhost:4200";
        var resetLink = $"{frontendUrl}/auth/reset-password?email={Uri.EscapeDataString(email)}&token={encodedToken}";

        await _emailService.SendAsync(
            email,
            "Reset your Creolive Digital password",
            $"<p>Click the link below to reset your password (valid for 1 hour):</p><p><a href=\"{resetLink}\">Reset Password</a></p>");

        return (true, "If that email exists, a password reset link has been sent.");
    }

    public async Task<(bool Success, string Message)> ResetPasswordAsync(ResetPasswordDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null) return (false, "Invalid reset request.");

        var decodedToken = Uri.UnescapeDataString(dto.Token);
        var result = await _userManager.ResetPasswordAsync(user, decodedToken, dto.NewPassword);
        if (!result.Succeeded)
            return (false, result.Errors.FirstOrDefault()?.Description ?? "Password reset failed.");

        return (true, "Password reset successfully. You can now log in.");
    }

    private string GenerateJwtToken(AppUser user, IList<string> roles)
    {
        var jwtKey = _config["Jwt:SecretKey"] ?? "fallback-dev-key-32chars-minimum!!";
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(JwtRegisteredClaimNames.Email, user.Email!),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(ClaimTypes.Name, $"{user.FirstName} {user.LastName}".Trim()),
        };
        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

        var expiry = int.TryParse(_config["Jwt:AccessTokenExpiryMinutes"] ?? _config["Jwt:AccessTokenExpirationMinutes"], out var m) ? m : 15;
        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expiry),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static string GenerateRefreshToken()
    {
        var randomBytes = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomBytes);
        return Convert.ToBase64String(randomBytes);
    }
}
