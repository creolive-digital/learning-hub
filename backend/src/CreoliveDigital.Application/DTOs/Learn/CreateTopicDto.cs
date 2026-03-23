using System.ComponentModel.DataAnnotations;

namespace CreoliveDigital.Application.DTOs.Learn;

public class CreateTopicDto
{
    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;
    public string TitleSi { get; set; } = string.Empty;
    [Required, MaxLength(250)]
    public string Slug { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string DescriptionSi { get; set; } = string.Empty;
    public string? CoverImageUrl { get; set; }
    public int SortOrder { get; set; }
    public bool IsPublished { get; set; }
    public string Language { get; set; } = "EN";
}

public class CreateLessonDto
{
    [Required]
    public int TopicId { get; set; }
    [Required, MaxLength(300)]
    public string Title { get; set; } = string.Empty;
    public string TitleSi { get; set; } = string.Empty;
    [Required, MaxLength(350)]
    public string Slug { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string ContentSi { get; set; } = string.Empty;
    public string? Summary { get; set; }
    public string? ThumbnailUrl { get; set; }
    public bool IsPremium { get; set; }
    public bool IsPublished { get; set; }
    public int SortOrder { get; set; }
    public int DurationMinutes { get; set; }
    public string Language { get; set; } = "EN";
}
