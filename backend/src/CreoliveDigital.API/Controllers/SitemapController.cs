using CreoliveDigital.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CreoliveDigital.API.Controllers;

[ApiController]
[Route("")]
public class SitemapController : ControllerBase
{
    private readonly IBlogService _blogService;
    private readonly ITopicService _topicService;
    private readonly IToolService _toolService;
    private readonly IConfiguration _config;

    public SitemapController(
        IBlogService blogService,
        ITopicService topicService,
        IToolService toolService,
        IConfiguration config)
    {
        _blogService = blogService;
        _topicService = topicService;
        _toolService = toolService;
        _config = config;
    }

    [HttpGet("sitemap.xml")]
    [Produces("application/xml")]
    public async Task<IActionResult> GetSitemap()
    {
        var baseUrl = _config["App:BaseUrl"]?.TrimEnd('/') ?? "https://creolive.digital";

        var staticUrls = new[]
        {
            new SitemapUrl(baseUrl + "/", "weekly", "1.0"),
            new SitemapUrl(baseUrl + "/learn", "weekly", "0.9"),
            new SitemapUrl(baseUrl + "/blog", "daily", "0.9"),
            new SitemapUrl(baseUrl + "/tools", "weekly", "0.8"),
            new SitemapUrl(baseUrl + "/pricing", "monthly", "0.7"),
        };

        var (blogPosts, _) = await _blogService.GetPostsAsync(page: 1, pageSize: 1000);
        var topics = await _topicService.GetAllTopicsAsync();
        var tools = await _toolService.GetAllToolsAsync();

        var xml = new System.Text.StringBuilder();
        xml.AppendLine(@"<?xml version=""1.0"" encoding=""UTF-8""?>");
        xml.AppendLine(@"<urlset xmlns=""http://www.sitemaps.org/schemas/sitemap/0.9"">");

        foreach (var url in staticUrls)
            AppendUrl(xml, url);

        foreach (var post in blogPosts)
            AppendUrl(xml, new SitemapUrl($"{baseUrl}/blog/{post.Slug}", "weekly", "0.8",
                post.PublishedAt?.ToString("yyyy-MM-dd")));

        foreach (var topic in topics)
            AppendUrl(xml, new SitemapUrl($"{baseUrl}/learn/{topic.Slug}", "weekly", "0.8"));

        foreach (var tool in tools)
            AppendUrl(xml, new SitemapUrl($"{baseUrl}/tools/{tool.Slug}", "monthly", "0.7"));

        xml.AppendLine("</urlset>");

        return Content(xml.ToString(), "application/xml");
    }

    private static void AppendUrl(System.Text.StringBuilder sb, SitemapUrl url)
    {
        sb.AppendLine("  <url>");
        sb.AppendLine($"    <loc>{System.Security.SecurityElement.Escape(url.Loc)}</loc>");
        if (url.LastMod != null)
            sb.AppendLine($"    <lastmod>{url.LastMod}</lastmod>");
        sb.AppendLine($"    <changefreq>{url.ChangeFreq}</changefreq>");
        sb.AppendLine($"    <priority>{url.Priority}</priority>");
        sb.AppendLine("  </url>");
    }

    private record SitemapUrl(string Loc, string ChangeFreq, string Priority, string? LastMod = null);
}
