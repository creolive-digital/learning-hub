namespace CreoliveDigital.Domain.Entities;

public enum CommentStatus { Pending, Approved, Rejected, Spam }

public class Comment : BaseEntity
{
    public string AuthorId { get; set; } = string.Empty;
    public int? BlogPostId { get; set; }
    public int? LessonId { get; set; }
    public int? ParentCommentId { get; set; }
    public string Content { get; set; } = string.Empty;
    public CommentStatus Status { get; set; } = CommentStatus.Pending;
    public bool IsEdited { get; set; } = false;

    // Navigation
    public AppUser Author { get; set; } = null!;
    public BlogPost? BlogPost { get; set; }
    public Lesson? Lesson { get; set; }
    public Comment? ParentComment { get; set; }
    public ICollection<Comment> Replies { get; set; } = [];
}
