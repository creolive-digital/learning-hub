using Microsoft.AspNetCore.Mvc;

namespace CreoliveDigital.API.Controllers;

[ApiController]
[Route("")]
public class RobotsController : ControllerBase
{
    private readonly IConfiguration _config;

    public RobotsController(IConfiguration config) => _config = config;

    [HttpGet("robots.txt")]
    [Produces("text/plain")]
    public IActionResult GetRobots()
    {
        var baseUrl = _config["App:BaseUrl"]?.TrimEnd('/') ?? "https://creolive.digital";
        var content = $@"User-agent: *
Allow: /
Disallow: /admin/
Disallow: /api/
Disallow: /auth/

Sitemap: {baseUrl}/sitemap.xml
";
        return Content(content, "text/plain");
    }
}
