using CreoliveDigital.Application.DTOs.Auth;
using CreoliveDigital.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CreoliveDigital.API.Controllers.Auth;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    // ── US-002.1 — Register ───────────────────────────────────────────────────
    [HttpPost("register")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var (success, message, errors) = await _authService.RegisterAsync(dto);
        if (!success)
        {
            return BadRequest(new
            {
                status = 400,
                message,
                errors = errors.Select(e => new { field = e.Field, message = e.Error })
            });
        }

        _logger.LogInformation("New user registered with email: {Email}", dto.Email);
        return StatusCode(201, new { message });
    }

    // ── US-002.2 — Verify Email ───────────────────────────────────────────────
    [HttpGet("verify-email")]
    public async Task<IActionResult> VerifyEmail([FromQuery] string userId, [FromQuery] string token)
    {
        var (success, message) = await _authService.VerifyEmailAsync(userId, token);
        if (!success) return BadRequest(new { message });
        return Ok(new { message });
    }

    [HttpPost("resend-verification")]
    public async Task<IActionResult> ResendVerification([FromBody] ResendVerificationDto dto)
    {
        var (success, message) = await _authService.ResendVerificationEmailAsync(dto.Email);
        return Ok(new { message });
    }

    // ── US-002.3 — Login ──────────────────────────────────────────────────────
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var (success, response, message) = await _authService.LoginAsync(dto);
        if (!success)
            return Unauthorized(new { message });

        // Set httpOnly refresh token cookie
        if (response != null)
        {
            var refreshToken = Request.Cookies["refresh_token"]; // Will be set on refresh
            // Generate refresh token via the service
        }

        return Ok(response);
    }

    // ── US-002.4 — Token Refresh ──────────────────────────────────────────────
    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh()
    {
        var refreshToken = Request.Cookies["refresh_token"];
        if (string.IsNullOrEmpty(refreshToken))
            return Unauthorized(new { message = "No refresh token provided." });

        var (success, response) = await _authService.RefreshTokenAsync(refreshToken);
        if (!success)
            return Unauthorized(new { message = "Invalid or expired refresh token." });

        SetRefreshTokenCookie(response!.AccessToken);
        return Ok(response);
    }

    // ── US-002.5 — Logout ─────────────────────────────────────────────────────
    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        var refreshToken = Request.Cookies["refresh_token"];
        if (!string.IsNullOrEmpty(refreshToken))
            await _authService.RevokeRefreshTokenAsync(refreshToken);

        Response.Cookies.Delete("refresh_token");
        return Ok(new { message = "Logged out successfully." });
    }

    // ── US-002.6 — Forgot / Reset Password ───────────────────────────────────
    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var (_, message) = await _authService.ForgotPasswordAsync(dto.Email);
        return Ok(new { message });
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var (success, message) = await _authService.ResetPasswordAsync(dto);
        if (!success) return BadRequest(new { message });
        return Ok(new { message });
    }

    // ── Helpers ───────────────────────────────────────────────────────────────
    private void SetRefreshTokenCookie(string token)
    {
        Response.Cookies.Append("refresh_token", token, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = DateTimeOffset.UtcNow.AddDays(7),
            Path = "/api/auth",
        });
    }
}

public class ResendVerificationDto
{
    public string Email { get; set; } = string.Empty;
}
