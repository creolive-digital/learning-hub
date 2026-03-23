using System.Security.Claims;
using CreoliveDigital.Application.DTOs.Blog;
using CreoliveDigital.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CreoliveDigital.API.Controllers;

[ApiController]
[Route("api/blog")]
public class BlogController : ControllerBase
{
    private readonly IBlogService _blogService;

    public BlogController(IBlogService blogService) => _blogService = blogService;

    // GET /api/blog
    [HttpGet]
    public async Task<IActionResult> GetPosts(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12,
        [FromQuery] string? category = null,
        [FromQuery] string? language = null)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var (posts, total) = await _blogService.GetPostsAsync(page, pageSize, category, language, userId);
        return Ok(new { posts, total, page, pageSize });
    }

    // GET /api/blog/:slug
    [HttpGet("{slug}")]
    public async Task<IActionResult> GetPost(string slug)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var post = await _blogService.GetPostBySlugAsync(slug, userId);
        if (post == null) return NotFound(new { message = "Post not found." });
        return Ok(post);
    }

    // POST /api/blog/:id/read
    [HttpPost("{id:int}/read")]
    [Authorize]
    public async Task<IActionResult> MarkRead(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var (success, message) = await _blogService.MarkReadAsync(id, userId);
        return Ok(new { message });
    }

    // GET /api/blog/categories
    [HttpGet("categories")]
    public async Task<IActionResult> GetCategories()
    {
        var categories = await _blogService.GetCategoriesAsync();
        return Ok(categories);
    }
}
