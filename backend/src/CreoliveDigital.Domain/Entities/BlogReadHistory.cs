namespace CreoliveDigital.Domain.Entities;

public class BlogReadHistory : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public int BlogPostId { get; set; }
    public DateTime ReadAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public AppUser User { get; set; } = null!;
    public BlogPost BlogPost { get; set; } = null!;
}
