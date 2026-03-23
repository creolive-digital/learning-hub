using CreoliveDigital.Domain.Enums;

namespace CreoliveDigital.Domain.Entities;

public class Lesson : BaseEntity
{
    public int TopicId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string TitleSi { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string ContentSi { get; set; } = string.Empty;
    public string? Summary { get; set; }
    public string? ThumbnailUrl { get; set; }
    public bool IsPremium { get; set; } = false;
    public bool IsPublished { get; set; } = false;
    public int SortOrder { get; set; } = 0;
    public Language Language { get; set; } = Language.EN;
    public int DurationMinutes { get; set; } = 0;

    // Navigation
    public Topic Topic { get; set; } = null!;
    public ICollection<LessonProgress> Progresses { get; set; } = [];
    public ICollection<Comment> Comments { get; set; } = [];
}
