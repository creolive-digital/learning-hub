using System.ComponentModel.DataAnnotations;

namespace CreoliveDigital.Application.DTOs.Comments;

public class CommentDto
{
    public int Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public string AuthorId { get; set; } = string.Empty;
    public string AuthorName { get; set; } = string.Empty;
    public string? AuthorAvatarUrl { get; set; }
    public int? ParentCommentId { get; set; }
    public int? BlogPostId { get; set; }
    public int? LessonId { get; set; }
    public bool IsEdited { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public List<CommentDto> Replies { get; set; } = [];
}

public class CreateCommentDto
{
    [Required, MaxLength(2000)]
    public string Content { get; set; } = string.Empty;
    public int? BlogPostId { get; set; }
    public int? LessonId { get; set; }
    public int? ParentCommentId { get; set; }
    // Honeypot field for spam protection
    public string? Website { get; set; }
}

public class ModerateCommentDto
{
    public string Action { get; set; } = string.Empty; // approve|reject|spam
}
