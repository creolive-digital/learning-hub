using CreoliveDigital.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CreoliveDigital.API.Controllers;

[ApiController]
[Route("api/tools")]
public class ToolsController : ControllerBase
{
    private readonly IToolService _toolService;
    public ToolsController(IToolService toolService) => _toolService = toolService;

    [HttpGet]
    public async Task<IActionResult> GetTools()
    {
        var tools = await _toolService.GetAllToolsAsync();
        return Ok(tools);
    }

    [HttpGet("featured")]
    public async Task<IActionResult> GetFeaturedTools()
    {
        var tools = await _toolService.GetFeaturedToolsAsync();
        return Ok(tools);
    }

    [HttpGet("{slug}")]
    public async Task<IActionResult> GetTool(string slug)
    {
        var tool = await _toolService.GetToolBySlugAsync(slug);
        if (tool == null) return NotFound(new { message = "Tool not found." });
        return Ok(tool);
    }
}
