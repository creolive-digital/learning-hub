using System.ComponentModel.DataAnnotations;

namespace CreoliveDigital.Application.DTOs.Tools;

public class ToolDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? IconUrl { get; set; }
    public bool IsFeatured { get; set; }
    public int SortOrder { get; set; }
}

public class ToolDetailDto : ToolDto
{
    public string? HtmlContent { get; set; }
}

public class CreateToolDto
{
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    [Required, MaxLength(120)]
    public string Slug { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? IconUrl { get; set; }
    public string? HtmlContent { get; set; }
    public bool IsPublished { get; set; }
    public bool IsFeatured { get; set; }
    public int SortOrder { get; set; }
}
