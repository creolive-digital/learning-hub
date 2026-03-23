using CreoliveDigital.Application.DTOs.Blog;
using CreoliveDigital.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CreoliveDigital.API.Controllers.Contributor;

[ApiController]
[Route("api/contributor")]
public class ContributorController : ControllerBase
{
    private readonly IContributorService _contributorService;
    private readonly IBlogService _blogService;

    public ContributorController(IContributorService contributorService, IBlogService blogService)
    {
        _contributorService = contributorService;
        _blogService = blogService;
    }

    /// <summary>POST /api/contributor/apply — submit contributor application</summary>
    [HttpPost("apply")]
    [Authorize]
    public async Task<IActionResult> Apply([FromBody] ContributorApplicationRequest dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null) return Unauthorized();

        var success = await _contributorService.ApplyAsync(userId, dto.Motivation, dto.SampleWorkUrl);
        if (!success)
            return Conflict(new { message = "You already have a pending application." });

        return Ok(new { message = "Application submitted successfully. We'll review it soon." });
    }

    /// <summary>GET /api/contributor/applications — admin list (AdminOnly)</summary>
    [HttpGet("applications")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> GetApplications()
    {
        var apps = await _contributorService.GetApplicationsAsync();
        return Ok(apps);
    }

    /// <summary>PUT /api/contributor/applications/{id}/review — admin approve/reject</summary>
    [HttpPut("applications/{id:int}/review")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> ReviewApplication(int id, [FromBody] ReviewContributorApplicationRequest dto)
    {
        var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        var success = await _contributorService.ReviewApplicationAsync(id, dto.Approve, dto.AdminNote, adminId);
        if (!success) return NotFound();
        return Ok(new { message = dto.Approve ? "Application approved." : "Application rejected." });
    }

    /// <summary>POST /api/contributor/{userId}/promote-editor — promote contributor to editor</summary>
    [HttpPost("{userId}/promote-editor")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> PromoteToEditor(string userId)
    {
        var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        var success = await _contributorService.PromoteToEditorAsync(userId, adminId);
        if (!success) return BadRequest(new { message = "User is not a Contributor or was not found." });
        return Ok(new { message = "User promoted to Editor." });
    }

    /// <summary>GET /api/contributor/my-posts — get contributor's own posts</summary>
    [HttpGet("my-posts")]
    [Authorize(Policy = "Contributor")]
    public async Task<IActionResult> GetMyPosts()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null) return Unauthorized();
        var posts = await _blogService.GetMyPostsAsync(userId);
        return Ok(posts);
    }

    /// <summary>POST /api/contributor/posts — create a new draft post</summary>
    [HttpPost("posts")]
    [Authorize(Policy = "Contributor")]
    public async Task<IActionResult> CreatePost([FromBody] CreateBlogPostDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null) return Unauthorized();
        var post = await _blogService.CreatePostAsync(userId, dto);
        return StatusCode(201, post);
    }

    /// <summary>POST /api/contributor/posts/{id}/submit — submit post for review</summary>
    [HttpPost("posts/{id:int}/submit")]
    [Authorize(Policy = "Contributor")]
    public async Task<IActionResult> SubmitForReview(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null) return Unauthorized();
        var success = await _blogService.SubmitForReviewAsync(id, userId);
        if (!success) return BadRequest(new { message = "Post not found or cannot be submitted." });
        return Ok(new { message = "Post submitted for review." });
    }
}

public class ContributorApplicationRequest
{
    public string Motivation { get; set; } = string.Empty;
    public string? SampleWorkUrl { get; set; }
}

public class ReviewContributorApplicationRequest
{
    public bool Approve { get; set; }
    public string? AdminNote { get; set; }
}
