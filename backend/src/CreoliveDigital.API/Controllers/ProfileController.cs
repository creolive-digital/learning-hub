using System.Security.Claims;
using CreoliveDigital.Application.DTOs.Profile;
using CreoliveDigital.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CreoliveDigital.API.Controllers;

[ApiController]
[Route("api/profile")]
[Authorize]
public class ProfileController : ControllerBase
{
    private readonly IProfileService _profileService;

    public ProfileController(IProfileService profileService) => _profileService = profileService;

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard()
    {
        var dashboard = await _profileService.GetDashboardAsync(UserId);
        if (dashboard == null) return NotFound();
        return Ok(dashboard);
    }

    [HttpGet("progress")]
    public async Task<IActionResult> GetProgress()
    {
        var progress = await _profileService.GetLearningProgressAsync(UserId);
        return Ok(progress);
    }

    [HttpGet("reading-history")]
    public async Task<IActionResult> GetReadingHistory()
    {
        var history = await _profileService.GetReadingHistoryAsync(UserId);
        return Ok(history);
    }

    [HttpGet]
    public async Task<IActionResult> GetProfile()
    {
        var profile = await _profileService.GetProfileAsync(UserId);
        if (profile == null) return NotFound();
        return Ok(profile);
    }

    [HttpPut]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var profile = await _profileService.UpdateProfileAsync(UserId, dto);
        if (profile == null) return NotFound();
        return Ok(profile);
    }

    [HttpGet("subscription")]
    public async Task<IActionResult> GetSubscription()
    {
        var sub = await _profileService.GetSubscriptionAsync(UserId);
        return Ok(sub);
    }
}
