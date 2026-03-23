using CreoliveDigital.Application.Interfaces;
using CreoliveDigital.Domain.Entities;
using CreoliveDigital.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CreoliveDigital.Infrastructure.Services;

public class ContributorService : IContributorService
{
    private readonly AppDbContext _db;
    private readonly UserManager<AppUser> _userManager;

    public ContributorService(AppDbContext db, UserManager<AppUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    public async Task<bool> ApplyAsync(string userId, string motivation, string? sampleWorkUrl)
    {
        // Prevent duplicate pending applications
        var existing = await _db.ContributorApplications
            .AnyAsync(a => a.UserId == userId && a.Status == ApplicationStatus.Pending);
        if (existing) return false;

        _db.ContributorApplications.Add(new ContributorApplication
        {
            UserId = userId,
            Motivation = motivation,
            SampleWorkUrl = sampleWorkUrl,
            Status = ApplicationStatus.Pending,
        });
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<IEnumerable<ContributorApplicationSummary>> GetApplicationsAsync()
    {
        var apps = await _db.ContributorApplications
            .Include(a => a.User)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();

        return apps.Select(a => new ContributorApplicationSummary(
            a.Id,
            a.UserId,
            a.User?.Email ?? "",
            a.User?.UserName ?? "",
            a.Motivation,
            a.SampleWorkUrl,
            a.Status.ToString(),
            a.CreatedAt,
            a.AdminNote,
            a.ReviewedAt
        ));
    }

    public async Task<bool> ReviewApplicationAsync(int applicationId, bool approve, string? adminNote, string adminUserId)
    {
        var app = await _db.ContributorApplications
            .Include(a => a.User)
            .FirstOrDefaultAsync(a => a.Id == applicationId);
        if (app == null) return false;

        app.Status = approve ? ApplicationStatus.Approved : ApplicationStatus.Rejected;
        app.AdminNote = adminNote;
        app.ReviewedAt = DateTime.UtcNow;
        app.ReviewedByUserId = adminUserId;
        await _db.SaveChangesAsync();

        if (approve && app.User != null)
        {
            if (!await _userManager.IsInRoleAsync(app.User, "Contributor"))
                await _userManager.AddToRoleAsync(app.User, "Contributor");
        }

        return true;
    }

    public async Task<bool> PromoteToEditorAsync(string userId, string adminUserId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return false;

        if (!await _userManager.IsInRoleAsync(user, "Contributor")) return false;

        await _userManager.AddToRoleAsync(user, "Editor");
        return true;
    }
}
