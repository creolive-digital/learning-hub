using CreoliveDigital.Application.DTOs.Blog;
using CreoliveDigital.Application.DTOs.Profile;
using CreoliveDigital.Application.Interfaces;
using CreoliveDigital.Domain.Entities;
using CreoliveDigital.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CreoliveDigital.Infrastructure.Services;

public class ProfileService : IProfileService
{
    private readonly AppDbContext _db;
    private readonly UserManager<AppUser> _userManager;

    public ProfileService(AppDbContext db, UserManager<AppUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    public async Task<DashboardDto?> GetDashboardAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return null;

        var roles = await _userManager.GetRolesAsync(user);
        var totalCompleted = await _db.LessonProgresses.CountAsync(lp => lp.UserId == userId && lp.IsCompleted);
        var totalRead = await _db.BlogReadHistories.CountAsync(rh => rh.UserId == userId);
        var totalComments = await _db.Comments.CountAsync(c => c.AuthorId == userId);
        var subscription = await GetSubscriptionAsync(userId);

        return new DashboardDto
        {
            User = MapUser(user, roles),
            TotalLessonsCompleted = totalCompleted,
            TotalBlogPostsRead = totalRead,
            TotalComments = totalComments,
            Subscription = subscription,
        };
    }

    public async Task<IEnumerable<LearningProgressDto>> GetLearningProgressAsync(string userId)
    {
        var topics = await _db.Topics
            .Include(t => t.Lessons.Where(l => l.IsPublished))
            .Where(t => t.IsPublished)
            .ToListAsync();

        var completedIds = await _db.LessonProgresses
            .Where(lp => lp.UserId == userId && lp.IsCompleted)
            .Select(lp => lp.LessonId)
            .ToListAsync();

        var completedSet = completedIds.ToHashSet();

        return topics
            .Where(t => t.Lessons.Any())
            .Select(t => new LearningProgressDto
            {
                TopicId = t.Id,
                TopicTitle = t.Title,
                TopicSlug = t.Slug,
                TotalLessons = t.Lessons.Count,
                CompletedLessons = t.Lessons.Count(l => completedSet.Contains(l.Id)),
            });
    }

    public async Task<IEnumerable<BlogPostSummaryDto>> GetReadingHistoryAsync(string userId)
    {
        var history = await _db.BlogReadHistories
            .Include(rh => rh.BlogPost).ThenInclude(b => b.Author)
            .Include(rh => rh.BlogPost).ThenInclude(b => b.Categories)
            .Include(rh => rh.BlogPost).ThenInclude(b => b.Tags)
            .Where(rh => rh.UserId == userId)
            .OrderByDescending(rh => rh.ReadAt)
            .Take(50)
            .ToListAsync();

        return history.Select(rh => new BlogPostSummaryDto
        {
            Id = rh.BlogPost.Id,
            Title = rh.BlogPost.Title,
            Slug = rh.BlogPost.Slug,
            Excerpt = rh.BlogPost.Excerpt,
            CoverImageUrl = rh.BlogPost.CoverImageUrl,
            PublishedAt = rh.BlogPost.PublishedAt,
            IsRead = true,
            Author = new AuthorDto
            {
                Id = rh.BlogPost.Author.Id,
                FullName = $"{rh.BlogPost.Author.FirstName} {rh.BlogPost.Author.LastName}".Trim(),
                AvatarUrl = rh.BlogPost.Author.AvatarUrl,
            },
            Categories = rh.BlogPost.Categories?.Select(c => c.Name).ToList() ?? [],
            Tags = rh.BlogPost.Tags?.Select(t => t.Name).ToList() ?? [],
        });
    }

    public async Task<UserProfileDto?> GetProfileAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return null;
        var roles = await _userManager.GetRolesAsync(user);
        return MapUser(user, roles);
    }

    public async Task<UserProfileDto?> UpdateProfileAsync(string userId, UpdateProfileDto dto)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return null;

        user.FirstName = dto.FirstName;
        user.LastName = dto.LastName;
        user.Bio = dto.Bio;
        user.AvatarUrl = dto.AvatarUrl;
        user.UpdatedAt = DateTime.UtcNow;

        await _userManager.UpdateAsync(user);
        var roles = await _userManager.GetRolesAsync(user);
        return MapUser(user, roles);
    }

    public async Task<SubscriptionSummaryDto?> GetSubscriptionAsync(string userId)
    {
        var sub = await _db.Subscriptions.FirstOrDefaultAsync(s => s.UserId == userId);
        if (sub == null) return new SubscriptionSummaryDto { Plan = "Free", Status = "active" };
        return new SubscriptionSummaryDto
        {
            Plan = sub.Plan.ToString(),
            Status = sub.Status.ToString(),
            ExpiresAt = sub.ExpiresAt,
            Provider = sub.Provider.ToString(),
        };
    }

    private static UserProfileDto MapUser(AppUser user, IList<string> roles) => new()
    {
        Id = user.Id,
        FirstName = user.FirstName,
        LastName = user.LastName,
        Email = user.Email!,
        Bio = user.Bio,
        AvatarUrl = user.AvatarUrl,
        Role = roles.FirstOrDefault() ?? "RegisteredUser",
        PreferredLanguage = user.PreferredLanguage.ToString(),
        CreatedAt = user.CreatedAt,
    };
}
