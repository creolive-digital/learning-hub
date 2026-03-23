using CreoliveDigital.Application.DTOs.Blog;
using CreoliveDigital.Application.DTOs.Profile;

namespace CreoliveDigital.Application.Interfaces;

public interface IProfileService
{
    Task<DashboardDto?> GetDashboardAsync(string userId);
    Task<IEnumerable<LearningProgressDto>> GetLearningProgressAsync(string userId);
    Task<IEnumerable<BlogPostSummaryDto>> GetReadingHistoryAsync(string userId);
    Task<UserProfileDto?> GetProfileAsync(string userId);
    Task<UserProfileDto?> UpdateProfileAsync(string userId, UpdateProfileDto dto);
    Task<SubscriptionSummaryDto?> GetSubscriptionAsync(string userId);
}
