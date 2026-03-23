using CreoliveDigital.Application.DTOs.Blog;
using CreoliveDigital.Application.Interfaces;
using CreoliveDigital.Domain.Entities;
using CreoliveDigital.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CreoliveDigital.Infrastructure.Services;

public class BlogService : IBlogService
{
    private readonly AppDbContext _db;

    public BlogService(AppDbContext db) => _db = db;

    public async Task<(IEnumerable<BlogPostSummaryDto> Posts, int Total)> GetPostsAsync(
        int page = 1, int pageSize = 12, string? category = null,
        string? language = null, string? userId = null)
    {
        var query = _db.BlogPosts
            .Include(b => b.Author)
            .Include(b => b.Categories)
            .Include(b => b.Tags)
            .Include(b => b.Comments)
            .Where(b => b.Status == BlogStatus.Published)
            .AsQueryable();

        if (!string.IsNullOrEmpty(category))
            query = query.Where(b => b.Categories.Any(c => c.Slug == category));

        if (!string.IsNullOrEmpty(language))
            query = query.Where(b => b.Language.ToString() == language.ToUpper());

        var total = await query.CountAsync();
        var posts = await query
            .OrderByDescending(b => b.PublishedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var readPostIds = new HashSet<int>();
        if (userId != null)
        {
            var ids = await _db.BlogReadHistories
                .Where(rh => rh.UserId == userId)
                .Select(rh => rh.BlogPostId)
                .ToListAsync();
            readPostIds = ids.ToHashSet();
        }

        return (posts.Select(b => MapToSummary(b, readPostIds.Contains(b.Id))), total);
    }

    public async Task<BlogPostDetailDto?> GetPostBySlugAsync(string slug, string? userId = null)
    {
        var post = await _db.BlogPosts
            .Include(b => b.Author)
            .Include(b => b.Categories)
            .Include(b => b.Tags)
            .Include(b => b.Comments.Where(c => c.Status == CommentStatus.Approved && c.ParentCommentId == null))
            .FirstOrDefaultAsync(b => b.Slug == slug && b.Status == BlogStatus.Published);

        if (post == null) return null;

        // Increment view count
        post.ViewCount++;
        await _db.SaveChangesAsync();

        bool isRead = false;
        if (userId != null)
            isRead = await _db.BlogReadHistories.AnyAsync(rh => rh.UserId == userId && rh.BlogPostId == post.Id);

        return MapToDetail(post, isRead);
    }

    public async Task<(bool Success, string Message)> MarkReadAsync(int postId, string userId)
    {
        var exists = await _db.BlogReadHistories
            .AnyAsync(rh => rh.UserId == userId && rh.BlogPostId == postId);

        if (!exists)
        {
            _db.BlogReadHistories.Add(new BlogReadHistory
            {
                UserId = userId,
                BlogPostId = postId,
                ReadAt = DateTime.UtcNow,
            });
            await _db.SaveChangesAsync();
        }

        return (true, "Marked as read.");
    }

    public async Task<IEnumerable<BlogCategoryDto>> GetCategoriesAsync()
    {
        return await _db.BlogCategories
            .Select(c => new BlogCategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                Slug = c.Slug,
                PostCount = c.Posts.Count(p => p.Status == BlogStatus.Published),
            })
            .ToListAsync();
    }

    public async Task<BlogPostDetailDto> CreatePostAsync(string authorId, CreateBlogPostDto dto)
    {
        var categories = await _db.BlogCategories.Where(c => dto.CategoryIds.Contains(c.Id)).ToListAsync();
        var tags = dto.Tags.Select(t => new BlogTag { Name = t, Slug = t.ToLower().Replace(" ", "-") }).ToList();

        var post = new BlogPost
        {
            AuthorId = authorId,
            Title = dto.Title,
            Slug = dto.Slug,
            Content = dto.Content,
            Excerpt = dto.Excerpt,
            CoverImageUrl = dto.CoverImageUrl,
            Status = BlogStatus.Draft,
            Categories = categories,
            Tags = tags,
        };
        _db.BlogPosts.Add(post);
        await _db.SaveChangesAsync();
        return new BlogPostDetailDto { Id = post.Id, Title = post.Title, Slug = post.Slug };
    }

    public async Task<BlogPostDetailDto?> UpdatePostAsync(int id, CreateBlogPostDto dto)
    {
        var post = await _db.BlogPosts.Include(b => b.Categories).Include(b => b.Tags).FirstOrDefaultAsync(b => b.Id == id);
        if (post == null) return null;

        post.Title = dto.Title;
        post.Slug = dto.Slug;
        post.Content = dto.Content;
        post.Excerpt = dto.Excerpt;
        post.CoverImageUrl = dto.CoverImageUrl;
        post.UpdatedAt = DateTime.UtcNow;

        var categories = await _db.BlogCategories.Where(c => dto.CategoryIds.Contains(c.Id)).ToListAsync();
        post.Categories = categories;
        await _db.SaveChangesAsync();
        return new BlogPostDetailDto { Id = post.Id, Title = post.Title, Slug = post.Slug };
    }

    public async Task<bool> DeletePostAsync(int id)
    {
        var post = await _db.BlogPosts.FindAsync(id);
        if (post == null) return false;
        _db.BlogPosts.Remove(post);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> PublishPostAsync(int id)
    {
        var post = await _db.BlogPosts.FindAsync(id);
        if (post == null) return false;
        post.Status = BlogStatus.Published;
        post.PublishedAt = DateTime.UtcNow;
        post.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ReturnPostAsync(int id, string feedback)
    {
        var post = await _db.BlogPosts.FindAsync(id);
        if (post == null) return false;
        post.Status = BlogStatus.Returned;
        post.ReviewerFeedback = feedback;
        post.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RejectPostAsync(int id, string reason)
    {
        var post = await _db.BlogPosts.FindAsync(id);
        if (post == null) return false;
        post.Status = BlogStatus.Rejected;
        post.RejectionReason = reason;
        post.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<BlogPostSummaryDto>> GetMyPostsAsync(string authorId)
    {
        var posts = await _db.BlogPosts
            .Include(b => b.Author)
            .Include(b => b.Categories)
            .Include(b => b.Tags)
            .Include(b => b.Comments)
            .Where(b => b.AuthorId == authorId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();
        return posts.Select(b => MapToSummary(b, false));
    }

    public async Task<bool> SubmitForReviewAsync(int id, string authorId)
    {
        var post = await _db.BlogPosts.FirstOrDefaultAsync(b => b.Id == id && b.AuthorId == authorId);
        if (post == null) return false;
        if (post.Status != BlogStatus.Draft && post.Status != BlogStatus.Returned) return false;
        post.Status = BlogStatus.UnderReview;
        post.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return true;
    }

    private static BlogPostSummaryDto MapToSummary(BlogPost b, bool isRead) => new()
    {
        Id = b.Id,
        Title = b.Title,
        Slug = b.Slug,
        Excerpt = b.Excerpt,
        CoverImageUrl = b.CoverImageUrl,
        Status = b.Status.ToString(),
        Language = b.Language.ToString(),
        PublishedAt = b.PublishedAt,
        ViewCount = b.ViewCount,
        CommentCount = b.Comments?.Count ?? 0,
        IsRead = isRead,
        Author = new AuthorDto
        {
            Id = b.Author.Id,
            FullName = $"{b.Author.FirstName} {b.Author.LastName}".Trim(),
            AvatarUrl = b.Author.AvatarUrl,
            Bio = b.Author.Bio,
        },
        Categories = b.Categories?.Select(c => c.Name).ToList() ?? [],
        Tags = b.Tags?.Select(t => t.Name).ToList() ?? [],
    };

    private static BlogPostDetailDto MapToDetail(BlogPost b, bool isRead) => new()
    {
        Id = b.Id,
        Title = b.Title,
        Slug = b.Slug,
        Content = b.Content,
        Excerpt = b.Excerpt,
        CoverImageUrl = b.CoverImageUrl,
        Status = b.Status.ToString(),
        Language = b.Language.ToString(),
        PublishedAt = b.PublishedAt,
        ViewCount = b.ViewCount,
        CommentCount = b.Comments?.Count ?? 0,
        IsRead = isRead,
        Author = new AuthorDto
        {
            Id = b.Author.Id,
            FullName = $"{b.Author.FirstName} {b.Author.LastName}".Trim(),
            AvatarUrl = b.Author.AvatarUrl,
            Bio = b.Author.Bio,
        },
        Categories = b.Categories?.Select(c => c.Name).ToList() ?? [],
        Tags = b.Tags?.Select(t => t.Name).ToList() ?? [],
    };
}
