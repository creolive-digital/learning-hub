using CreoliveDigital.Application.DTOs.Blog;

namespace CreoliveDigital.Application.Interfaces;

public interface IBlogService
{
    Task<(IEnumerable<BlogPostSummaryDto> Posts, int Total)> GetPostsAsync(
        int page = 1, int pageSize = 12, string? category = null,
        string? language = null, string? userId = null);
    Task<BlogPostDetailDto?> GetPostBySlugAsync(string slug, string? userId = null);
    Task<(bool Success, string Message)> MarkReadAsync(int postId, string userId);
    Task<IEnumerable<BlogCategoryDto>> GetCategoriesAsync();
    Task<BlogPostDetailDto> CreatePostAsync(string authorId, CreateBlogPostDto dto);
    Task<BlogPostDetailDto?> UpdatePostAsync(int id, CreateBlogPostDto dto);
    Task<bool> DeletePostAsync(int id);
    Task<bool> PublishPostAsync(int id);
    Task<bool> ReturnPostAsync(int id, string feedback);
    Task<bool> RejectPostAsync(int id, string reason);
    Task<IEnumerable<BlogPostSummaryDto>> GetMyPostsAsync(string authorId);
    Task<bool> SubmitForReviewAsync(int id, string authorId);
}
