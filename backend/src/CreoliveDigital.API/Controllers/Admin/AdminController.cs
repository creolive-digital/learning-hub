using CreoliveDigital.Application.DTOs.Admin;
using CreoliveDigital.Application.DTOs.Blog;
using CreoliveDigital.Application.DTOs.Comments;
using CreoliveDigital.Application.DTOs.Learn;
using CreoliveDigital.Application.DTOs.Tools;
using CreoliveDigital.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CreoliveDigital.API.Controllers.Admin;

[ApiController]
[Route("api/admin")]
[Authorize(Policy = "AdminOnly")]
public class AdminController : ControllerBase
{
    private readonly IAdminService _adminService;
    private readonly IBlogService _blogService;
    private readonly ITopicService _topicService;
    private readonly ILessonService _lessonService;
    private readonly IToolService _toolService;
    private readonly ICommentService _commentService;
    private readonly IPaymentService _paymentService;
    private readonly IContributorService _contributorService;

    public AdminController(
        IAdminService adminService,
        IBlogService blogService,
        ITopicService topicService,
        ILessonService lessonService,
        IToolService toolService,
        ICommentService commentService,
        IPaymentService paymentService,
        IContributorService contributorService)
    {
        _adminService = adminService;
        _blogService = blogService;
        _topicService = topicService;
        _lessonService = lessonService;
        _toolService = toolService;
        _commentService = commentService;
        _paymentService = paymentService;
        _contributorService = contributorService;
    }

    // ── Dashboard Stats ───────────────────────────────────────────────────────
    [HttpGet("stats")]
    public async Task<IActionResult> GetStats()
    {
        var stats = await _adminService.GetStatsAsync();
        return Ok(stats);
    }

    // ── Users ─────────────────────────────────────────────────────────────────
    [HttpGet("users")]
    public async Task<IActionResult> GetUsers()
    {
        var users = await _adminService.GetUsersAsync();
        return Ok(users);
    }

    [HttpPut("users/{userId}/role")]
    public async Task<IActionResult> UpdateUserRole(string userId, [FromBody] UpdateUserRoleDto dto)
    {
        var success = await _adminService.UpdateUserRoleAsync(userId, dto.Role);
        if (!success) return NotFound();
        return Ok(new { message = "Role updated." });
    }

    // ── Topics CRUD ───────────────────────────────────────────────────────────
    [HttpGet("topics")]
    public async Task<IActionResult> GetTopics()
    {
        var topics = await _topicService.GetAllTopicsAsync();
        return Ok(topics);
    }

    [HttpPost("topics")]
    public async Task<IActionResult> CreateTopic([FromBody] CreateTopicDto dto)
    {
        var topic = await _topicService.CreateTopicAsync(dto);
        return StatusCode(201, topic);
    }

    [HttpPut("topics/{id:int}")]
    public async Task<IActionResult> UpdateTopic(int id, [FromBody] CreateTopicDto dto)
    {
        var topic = await _topicService.UpdateTopicAsync(id, dto);
        if (topic == null) return NotFound();
        return Ok(topic);
    }

    [HttpDelete("topics/{id:int}")]
    public async Task<IActionResult> DeleteTopic(int id)
    {
        var deleted = await _topicService.DeleteTopicAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }

    // ── Lessons CRUD ──────────────────────────────────────────────────────────
    [HttpPost("lessons")]
    public async Task<IActionResult> CreateLesson([FromBody] CreateLessonDto dto)
    {
        var lesson = await _lessonService.CreateLessonAsync(dto);
        return StatusCode(201, lesson);
    }

    [HttpPut("lessons/{id:int}")]
    public async Task<IActionResult> UpdateLesson(int id, [FromBody] CreateLessonDto dto)
    {
        var lesson = await _lessonService.UpdateLessonAsync(id, dto);
        if (lesson == null) return NotFound();
        return Ok(lesson);
    }

    [HttpDelete("lessons/{id:int}")]
    public async Task<IActionResult> DeleteLesson(int id)
    {
        var deleted = await _lessonService.DeleteLessonAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }

    // ── Blog CRUD ─────────────────────────────────────────────────────────────
    [HttpGet("blog")]
    public async Task<IActionResult> GetBlogPosts([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var (posts, total) = await _blogService.GetPostsAsync(page, pageSize);
        return Ok(new { posts, total });
    }

    [HttpPut("blog/{id:int}/publish")]
    public async Task<IActionResult> PublishPost(int id)
    {
        var result = await _blogService.PublishPostAsync(id);
        if (!result) return NotFound();
        return Ok(new { message = "Post published." });
    }

    [HttpPut("blog/{id:int}/return")]
    public async Task<IActionResult> ReturnPost(int id, [FromBody] FeedbackDto dto)
    {
        var result = await _blogService.ReturnPostAsync(id, dto.Feedback);
        if (!result) return NotFound();
        return Ok(new { message = "Post returned to author." });
    }

    [HttpPut("blog/{id:int}/reject")]
    public async Task<IActionResult> RejectPost(int id, [FromBody] FeedbackDto dto)
    {
        var result = await _blogService.RejectPostAsync(id, dto.Feedback);
        if (!result) return NotFound();
        return Ok(new { message = "Post rejected." });
    }

    [HttpDelete("blog/{id:int}")]
    public async Task<IActionResult> DeletePost(int id)
    {
        var deleted = await _blogService.DeletePostAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }

    // ── Tools CRUD ────────────────────────────────────────────────────────────
    [HttpPost("tools")]
    public async Task<IActionResult> CreateTool([FromBody] CreateToolDto dto)
    {
        var tool = await _toolService.CreateToolAsync(dto);
        return StatusCode(201, tool);
    }

    [HttpPut("tools/{id:int}")]
    public async Task<IActionResult> UpdateTool(int id, [FromBody] CreateToolDto dto)
    {
        var tool = await _toolService.UpdateToolAsync(id, dto);
        if (tool == null) return NotFound();
        return Ok(tool);
    }

    [HttpDelete("tools/{id:int}")]
    public async Task<IActionResult> DeleteTool(int id)
    {
        var deleted = await _toolService.DeleteToolAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }

    // ── Comment Moderation ────────────────────────────────────────────────────
    [HttpGet("comments")]
    public async Task<IActionResult> GetPendingComments()
    {
        var comments = await _commentService.GetPendingCommentsAsync();
        return Ok(comments);
    }

    [HttpPut("comments/{id:int}/{action}")]
    public async Task<IActionResult> ModerateComment(int id, string action)
    {
        var result = await _commentService.ModerateCommentAsync(id, action);
        if (!result) return NotFound();
        return Ok(new { message = $"Comment {action}d." });
    }

    // ── Subscription Management ───────────────────────────────────────────────
    [HttpGet("subscriptions")]
    public async Task<IActionResult> GetSubscriptions()
    {
        var subs = await _paymentService.GetAllSubscriptionsAsync();
        return Ok(subs);
    }

    [HttpDelete("subscriptions/{id:int}")]
    public async Task<IActionResult> CancelSubscription(int id)
    {
        var success = await _paymentService.CancelSubscriptionAsync(id);
        if (!success) return NotFound();
        return Ok(new { message = "Subscription cancelled." });
    }

    // ── Contributor Applications ──────────────────────────────────────────────
    [HttpGet("contributor-applications")]
    public async Task<IActionResult> GetContributorApplications()
    {
        var apps = await _contributorService.GetApplicationsAsync();
        return Ok(apps);
    }

    [HttpPut("contributor-applications/{id:int}/review")]
    public async Task<IActionResult> ReviewContributorApplication(int id, [FromBody] ReviewApplicationDto dto)
    {
        var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        var success = await _contributorService.ReviewApplicationAsync(id, dto.Approve, dto.AdminNote, adminId);
        if (!success) return NotFound();
        return Ok(new { message = dto.Approve ? "Application approved." : "Application rejected." });
    }

    [HttpPost("contributor-applications/{userId}/promote-editor")]
    public async Task<IActionResult> PromoteToEditor(string userId)
    {
        var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        var success = await _contributorService.PromoteToEditorAsync(userId, adminId);
        if (!success) return BadRequest(new { message = "User is not a Contributor." });
        return Ok(new { message = "User promoted to Editor." });
    }
}

public class FeedbackDto
{
    public string Feedback { get; set; } = string.Empty;
}

public class ReviewApplicationDto
{
    public bool Approve { get; set; }
    public string? AdminNote { get; set; }
}
