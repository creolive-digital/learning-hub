using CreoliveDigital.Application.DTOs.Comments;

namespace CreoliveDigital.Application.Interfaces;

public interface ICommentService
{
    Task<IEnumerable<CommentDto>> GetCommentsAsync(int? blogPostId = null, int? lessonId = null);
    Task<(bool Success, CommentDto? Comment, string Message)> CreateCommentAsync(string userId, CreateCommentDto dto);
    Task<bool> ModerateCommentAsync(int commentId, string action);
    Task<IEnumerable<CommentDto>> GetPendingCommentsAsync();
}
