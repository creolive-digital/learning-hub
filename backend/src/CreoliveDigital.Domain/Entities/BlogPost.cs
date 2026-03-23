using CreoliveDigital.Domain.Enums;

namespace CreoliveDigital.Domain.Entities;

public enum BlogStatus { Draft, UnderReview, Published, Returned, Rejected }

public class BlogPost : BaseEntity
{
    public string AuthorId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string? Excerpt { get; set; }
    public string? CoverImageUrl { get; set; }
    public BlogStatus Status { get; set; } = BlogStatus.Draft;
    public Language Language { get; set; } = Language.EN;
    public DateTime? PublishedAt { get; set; }
    public string? ReviewerFeedback { get; set; }
    public string? RejectionReason { get; set; }
    public int ViewCount { get; set; } = 0;

    // Navigation
    public AppUser Author { get; set; } = null!;
    public ICollection<BlogCategory> Categories { get; set; } = [];
    public ICollection<BlogTag> Tags { get; set; } = [];
    public ICollection<Comment> Comments { get; set; } = [];
    public ICollection<BlogReadHistory> ReadHistories { get; set; } = [];
}
