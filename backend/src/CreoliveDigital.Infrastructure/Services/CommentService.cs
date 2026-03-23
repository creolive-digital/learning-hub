using CreoliveDigital.Application.DTOs.Comments;
using CreoliveDigital.Application.Interfaces;
using CreoliveDigital.Domain.Entities;
using CreoliveDigital.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CreoliveDigital.Infrastructure.Services;

public class CommentService : ICommentService
{
    private readonly AppDbContext _db;

    public CommentService(AppDbContext db) => _db = db;

    public async Task<IEnumerable<CommentDto>> GetCommentsAsync(int? blogPostId = null, int? lessonId = null)
    {
        var query = _db.Comments
            .Include(c => c.Author)
            .Include(c => c.Replies).ThenInclude(r => r.Author)
            .Where(c => c.Status == CommentStatus.Approved && c.ParentCommentId == null)
            .AsQueryable();

        if (blogPostId.HasValue) query = query.Where(c => c.BlogPostId == blogPostId);
        if (lessonId.HasValue) query = query.Where(c => c.LessonId == lessonId);

        var comments = await query.OrderByDescending(c => c.CreatedAt).ToListAsync();
        return comments.Select(MapToDto);
    }

    public async Task<(bool Success, CommentDto? Comment, string Message)> CreateCommentAsync(
        string userId, CreateCommentDto dto)
    {
        // Spam protection: honeypot
        if (!string.IsNullOrEmpty(dto.Website))
            return (false, null, "Spam detected.");

        if (dto.BlogPostId == null && dto.LessonId == null)
            return (false, null, "Either blogPostId or lessonId is required.");

        var comment = new Comment
        {
            AuthorId = userId,
            Content = dto.Content,
            BlogPostId = dto.BlogPostId,
            LessonId = dto.LessonId,
            ParentCommentId = dto.ParentCommentId,
            Status = CommentStatus.Pending,
        };

        _db.Comments.Add(comment);
        await _db.SaveChangesAsync();

        // Reload with author
        var created = await _db.Comments.Include(c => c.Author).FirstAsync(c => c.Id == comment.Id);
        return (true, MapToDto(created), "Comment submitted and pending moderation.");
    }

    public async Task<bool> ModerateCommentAsync(int commentId, string action)
    {
        var comment = await _db.Comments.FindAsync(commentId);
        if (comment == null) return false;

        comment.Status = action.ToLower() switch
        {
            "approve" => CommentStatus.Approved,
            "reject" => CommentStatus.Rejected,
            "spam" => CommentStatus.Spam,
            _ => comment.Status,
        };
        comment.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<CommentDto>> GetPendingCommentsAsync()
    {
        var comments = await _db.Comments
            .Include(c => c.Author)
            .Where(c => c.Status == CommentStatus.Pending)
            .OrderBy(c => c.CreatedAt)
            .ToListAsync();
        return comments.Select(MapToDto);
    }

    private static CommentDto MapToDto(Comment c) => new()
    {
        Id = c.Id,
        Content = c.Content,
        AuthorId = c.AuthorId,
        AuthorName = c.Author != null ? $"{c.Author.FirstName} {c.Author.LastName}".Trim() : "Unknown",
        AuthorAvatarUrl = c.Author?.AvatarUrl,
        ParentCommentId = c.ParentCommentId,
        BlogPostId = c.BlogPostId,
        LessonId = c.LessonId,
        IsEdited = c.IsEdited,
        Status = c.Status.ToString(),
        CreatedAt = c.CreatedAt,
        Replies = c.Replies?.Where(r => r.Status == CommentStatus.Approved)
            .Select(r => new CommentDto
            {
                Id = r.Id,
                Content = r.Content,
                AuthorId = r.AuthorId,
                AuthorName = r.Author != null ? $"{r.Author.FirstName} {r.Author.LastName}".Trim() : "Unknown",
                AuthorAvatarUrl = r.Author?.AvatarUrl,
                ParentCommentId = r.ParentCommentId,
                IsEdited = r.IsEdited,
                Status = r.Status.ToString(),
                CreatedAt = r.CreatedAt,
            }).ToList() ?? [],
    };
}
