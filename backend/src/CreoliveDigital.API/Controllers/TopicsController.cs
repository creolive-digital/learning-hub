using System.Security.Claims;
using CreoliveDigital.Application.DTOs.Learn;
using CreoliveDigital.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CreoliveDigital.API.Controllers;

[ApiController]
[Route("api/topics")]
public class TopicsController : ControllerBase
{
    private readonly ITopicService _topicService;
    private readonly ILessonService _lessonService;

    public TopicsController(ITopicService topicService, ILessonService lessonService)
    {
        _topicService = topicService;
        _lessonService = lessonService;
    }

    // GET /api/topics
    [HttpGet]
    public async Task<IActionResult> GetTopics([FromQuery] string? language = null)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var topics = await _topicService.GetAllTopicsAsync(userId, language);
        return Ok(topics);
    }

    // GET /api/topics/:slug
    [HttpGet("{slug}")]
    public async Task<IActionResult> GetTopic(string slug)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var topic = await _topicService.GetTopicBySlugAsync(slug, userId);
        if (topic == null) return NotFound(new { message = "Topic not found." });
        return Ok(topic);
    }

    // GET /api/lessons/:slug
    [HttpGet("~/api/lessons/{slug}")]
    public async Task<IActionResult> GetLesson(string slug)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var lesson = await _lessonService.GetLessonBySlugAsync(slug, userId);
        if (lesson == null) return NotFound(new { message = "Lesson not found." });

        // Premium gating: if lesson is premium and user not authorized
        if (lesson.IsPremium)
        {
            var roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
            if (!roles.Contains("PremiumUser") && !roles.Contains("Admin"))
            {
                // Return metadata but gate the content
                lesson.Content = string.Empty;
                lesson.ContentSi = string.Empty;
                return Ok(new { lesson, isPremiumGated = true });
            }
        }

        return Ok(new { lesson, isPremiumGated = false });
    }

    // POST /api/progress
    [HttpPost("~/api/progress")]
    [Authorize]
    public async Task<IActionResult> TrackProgress([FromBody] ProgressUpsertDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var (success, message) = await _lessonService.TrackProgressAsync(userId, dto);
        if (!success) return BadRequest(new { message });
        return Ok(new { message });
    }
}
