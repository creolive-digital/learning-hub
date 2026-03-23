using CreoliveDigital.Application.DTOs.Tools;
using CreoliveDigital.Application.Interfaces;
using CreoliveDigital.Domain.Entities;
using CreoliveDigital.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CreoliveDigital.Infrastructure.Services;

public class ToolService : IToolService
{
    private readonly AppDbContext _db;
    public ToolService(AppDbContext db) => _db = db;

    public async Task<IEnumerable<ToolDto>> GetAllToolsAsync()
    {
        return await _db.Tools
            .Where(t => t.IsPublished)
            .OrderBy(t => t.SortOrder)
            .Select(t => new ToolDto { Id = t.Id, Name = t.Name, Slug = t.Slug, Description = t.Description, IconUrl = t.IconUrl, IsFeatured = t.IsFeatured, SortOrder = t.SortOrder })
            .ToListAsync();
    }

    public async Task<IEnumerable<ToolDto>> GetFeaturedToolsAsync()
    {
        return await _db.Tools
            .Where(t => t.IsPublished && t.IsFeatured)
            .OrderBy(t => t.SortOrder)
            .Select(t => new ToolDto { Id = t.Id, Name = t.Name, Slug = t.Slug, Description = t.Description, IconUrl = t.IconUrl, IsFeatured = t.IsFeatured, SortOrder = t.SortOrder })
            .ToListAsync();
    }

    public async Task<ToolDetailDto?> GetToolBySlugAsync(string slug)
    {
        var tool = await _db.Tools.FirstOrDefaultAsync(t => t.Slug == slug && t.IsPublished);
        if (tool == null) return null;
        return new ToolDetailDto { Id = tool.Id, Name = tool.Name, Slug = tool.Slug, Description = tool.Description, IconUrl = tool.IconUrl, IsFeatured = tool.IsFeatured, SortOrder = tool.SortOrder, HtmlContent = tool.HtmlContent };
    }

    public async Task<ToolDto> CreateToolAsync(CreateToolDto dto)
    {
        var tool = new Tool { Name = dto.Name, Slug = dto.Slug, Description = dto.Description, IconUrl = dto.IconUrl, HtmlContent = dto.HtmlContent, IsPublished = dto.IsPublished, IsFeatured = dto.IsFeatured, SortOrder = dto.SortOrder };
        _db.Tools.Add(tool);
        await _db.SaveChangesAsync();
        return new ToolDto { Id = tool.Id, Name = tool.Name, Slug = tool.Slug };
    }

    public async Task<ToolDto?> UpdateToolAsync(int id, CreateToolDto dto)
    {
        var tool = await _db.Tools.FindAsync(id);
        if (tool == null) return null;
        tool.Name = dto.Name; tool.Slug = dto.Slug; tool.Description = dto.Description;
        tool.IconUrl = dto.IconUrl; tool.HtmlContent = dto.HtmlContent;
        tool.IsPublished = dto.IsPublished; tool.IsFeatured = dto.IsFeatured;
        tool.SortOrder = dto.SortOrder; tool.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return new ToolDto { Id = tool.Id, Name = tool.Name, Slug = tool.Slug };
    }

    public async Task<bool> DeleteToolAsync(int id)
    {
        var tool = await _db.Tools.FindAsync(id);
        if (tool == null) return false;
        _db.Tools.Remove(tool);
        await _db.SaveChangesAsync();
        return true;
    }
}
