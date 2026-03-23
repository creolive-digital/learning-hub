using System.ComponentModel.DataAnnotations;

namespace CreoliveDigital.Application.DTOs.Profile;

public class DashboardDto
{
    public UserProfileDto User { get; set; } = new();
    public int TotalLessonsCompleted { get; set; }
    public int TotalBlogPostsRead { get; set; }
    public int TotalComments { get; set; }
    public List<RecentActivityDto> RecentActivity { get; set; } = [];
    public SubscriptionSummaryDto? Subscription { get; set; }
}

public class UserProfileDto
{
    public string Id { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName => $"{FirstName} {LastName}".Trim();
    public string Email { get; set; } = string.Empty;
    public string? Bio { get; set; }
    public string? AvatarUrl { get; set; }
    public string Role { get; set; } = string.Empty;
    public string PreferredLanguage { get; set; } = "EN";
    public DateTime CreatedAt { get; set; }
}

public class UpdateProfileDto
{
    [MaxLength(50)]
    public string FirstName { get; set; } = string.Empty;
    [MaxLength(50)]
    public string LastName { get; set; } = string.Empty;
    [MaxLength(500)]
    public string? Bio { get; set; }
    public string? AvatarUrl { get; set; }
    public string PreferredLanguage { get; set; } = "EN";
}

public class RecentActivityDto
{
    public string Type { get; set; } = string.Empty; // lesson|blog|comment
    public string Title { get; set; } = string.Empty;
    public string? Url { get; set; }
    public DateTime Date { get; set; }
}

public class LearningProgressDto
{
    public int TopicId { get; set; }
    public string TopicTitle { get; set; } = string.Empty;
    public string TopicSlug { get; set; } = string.Empty;
    public int TotalLessons { get; set; }
    public int CompletedLessons { get; set; }
    public int ProgressPercent => TotalLessons > 0 ? (int)Math.Round((double)CompletedLessons / TotalLessons * 100) : 0;
}

public class SubscriptionSummaryDto
{
    public string Plan { get; set; } = "Free";
    public string Status { get; set; } = string.Empty;
    public DateTime? ExpiresAt { get; set; }
    public string? Provider { get; set; }
}
