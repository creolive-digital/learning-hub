using System.Security.Claims;
using CreoliveDigital.Application.DTOs.Comments;
using CreoliveDigital.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CreoliveDigital.API.Controllers;

[ApiController]
[Route("api/comments")]
public class CommentsController : ControllerBase
{
    private readonly ICommentService _commentService;

    public CommentsController(ICommentService commentService) => _commentService = commentService;

    // GET /api/comments?blogPostId=&lessonId=
    [HttpGet]
    public async Task<IActionResult> GetComments(
        [FromQuery] int? blogPostId = null,
        [FromQuery] int? lessonId = null)
    {
        var comments = await _commentService.GetCommentsAsync(blogPostId, lessonId);
        return Ok(comments);
    }

    // POST /api/comments
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> CreateComment([FromBody] CreateCommentDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var (success, comment, message) = await _commentService.CreateCommentAsync(userId, dto);
        if (!success) return BadRequest(new { message });
        return StatusCode(201, new { comment, message });
    }
}
