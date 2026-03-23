namespace CreoliveDigital.Application.DTOs.Learn;

public class TopicDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string TitleSi { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string DescriptionSi { get; set; } = string.Empty;
    public string? CoverImageUrl { get; set; }
    public int SortOrder { get; set; }
    public int LessonCount { get; set; }
    public int CompletedLessons { get; set; }
    public string Language { get; set; } = "EN";
}

public class LessonSummaryDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string TitleSi { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Summary { get; set; }
    public string? ThumbnailUrl { get; set; }
    public bool IsPremium { get; set; }
    public bool IsCompleted { get; set; }
    public int SortOrder { get; set; }
    public int DurationMinutes { get; set; }
    public string Language { get; set; } = "EN";
}

public class LessonDetailDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string TitleSi { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string ContentSi { get; set; } = string.Empty;
    public string? Summary { get; set; }
    public string? ThumbnailUrl { get; set; }
    public bool IsPremium { get; set; }
    public bool IsCompleted { get; set; }
    public int SortOrder { get; set; }
    public int DurationMinutes { get; set; }
    public string Language { get; set; } = "EN";
    public TopicDto Topic { get; set; } = new();
}

public class TopicDetailDto : TopicDto
{
    public List<LessonSummaryDto> Lessons { get; set; } = [];
    public int ProgressPercent { get; set; }
}

public class ProgressUpsertDto
{
    public int LessonId { get; set; }
    public bool IsCompleted { get; set; } = true;
}
