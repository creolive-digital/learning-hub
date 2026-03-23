using CreoliveDigital.Domain.Enums;

namespace CreoliveDigital.Domain.Entities;

public class Topic : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string TitleSi { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string DescriptionSi { get; set; } = string.Empty;
    public string? CoverImageUrl { get; set; }
    public int SortOrder { get; set; } = 0;
    public bool IsPublished { get; set; } = false;
    public Language Language { get; set; } = Language.EN;

    // Navigation
    public ICollection<Lesson> Lessons { get; set; } = [];
}
