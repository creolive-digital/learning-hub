using CreoliveDigital.Application.DTOs.Admin;
using CreoliveDigital.Application.Interfaces;
using CreoliveDigital.Domain.Entities;
using CreoliveDigital.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CreoliveDigital.Infrastructure.Services;

public class AdminService : IAdminService
{
    private readonly AppDbContext _db;
    private readonly UserManager<AppUser> _userManager;

    public AdminService(AppDbContext db, UserManager<AppUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    public async Task<AdminStatsDto> GetStatsAsync()
    {
        return new AdminStatsDto
        {
            TotalUsers = await _userManager.Users.CountAsync(),
            TotalTopics = await _db.Topics.CountAsync(),
            TotalLessons = await _db.Lessons.CountAsync(),
            TotalBlogPosts = await _db.BlogPosts.CountAsync(),
            TotalPendingPosts = await _db.BlogPosts.CountAsync(b => b.Status == BlogStatus.UnderReview),
            TotalPendingComments = await _db.Comments.CountAsync(c => c.Status == CommentStatus.Pending),
            TotalTools = await _db.Tools.CountAsync(),
            TotalActiveSubscriptions = await _db.Subscriptions.CountAsync(s => s.Status == SubscriptionStatus.Active),
        };
    }

    public async Task<IEnumerable<AdminUserDto>> GetUsersAsync()
    {
        var users = await _userManager.Users.OrderByDescending(u => u.CreatedAt).ToListAsync();
        var result = new List<AdminUserDto>();
        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            result.Add(new AdminUserDto
            {
                Id = user.Id,
                Email = user.Email!,
                FullName = $"{user.FirstName} {user.LastName}".Trim(),
                Role = roles.FirstOrDefault() ?? "RegisteredUser",
                IsEmailVerified = user.IsEmailVerified,
                CreatedAt = user.CreatedAt,
            });
        }
        return result;
    }

    public async Task<bool> UpdateUserRoleAsync(string userId, string role)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return false;

        var currentRoles = await _userManager.GetRolesAsync(user);
        await _userManager.RemoveFromRolesAsync(user, currentRoles);
        await _userManager.AddToRoleAsync(user, role);

        user.UpdatedAt = DateTime.UtcNow;
        await _userManager.UpdateAsync(user);
        return true;
    }
}
