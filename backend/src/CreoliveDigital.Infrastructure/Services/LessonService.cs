using CreoliveDigital.Application.DTOs.Learn;
using CreoliveDigital.Application.Interfaces;
using CreoliveDigital.Domain.Entities;
using CreoliveDigital.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CreoliveDigital.Infrastructure.Services;

public class LessonService : ILessonService
{
    private readonly AppDbContext _db;

    public LessonService(AppDbContext db) => _db = db;

    public async Task<LessonDetailDto?> GetLessonBySlugAsync(string slug, string? userId = null)
    {
        var lesson = await _db.Lessons
            .Include(l => l.Topic)
            .FirstOrDefaultAsync(l => l.Slug == slug && l.IsPublished);

        if (lesson == null) return null;

        bool isCompleted = false;
        if (userId != null)
        {
            isCompleted = await _db.LessonProgresses
                .AnyAsync(lp => lp.UserId == userId && lp.LessonId == lesson.Id && lp.IsCompleted);
        }

        return new LessonDetailDto
        {
            Id = lesson.Id,
            Title = lesson.Title,
            TitleSi = lesson.TitleSi,
            Slug = lesson.Slug,
            Content = lesson.Content,
            ContentSi = lesson.ContentSi,
            Summary = lesson.Summary,
            ThumbnailUrl = lesson.ThumbnailUrl,
            IsPremium = lesson.IsPremium,
            IsCompleted = isCompleted,
            SortOrder = lesson.SortOrder,
            DurationMinutes = lesson.DurationMinutes,
            Language = lesson.Language.ToString(),
            Topic = new TopicDto
            {
                Id = lesson.Topic.Id,
                Title = lesson.Topic.Title,
                TitleSi = lesson.Topic.TitleSi,
                Slug = lesson.Topic.Slug,
            },
        };
    }

    public async Task<(bool Success, string Message)> TrackProgressAsync(string userId, ProgressUpsertDto dto)
    {
        var lesson = await _db.Lessons.FindAsync(dto.LessonId);
        if (lesson == null) return (false, "Lesson not found.");

        var existing = await _db.LessonProgresses
            .FirstOrDefaultAsync(lp => lp.UserId == userId && lp.LessonId == dto.LessonId);

        if (existing == null)
        {
            _db.LessonProgresses.Add(new LessonProgress
            {
                UserId = userId,
                LessonId = dto.LessonId,
                IsCompleted = dto.IsCompleted,
                CompletedAt = dto.IsCompleted ? DateTime.UtcNow : null,
            });
        }
        else
        {
            existing.IsCompleted = dto.IsCompleted;
            existing.CompletedAt = dto.IsCompleted ? DateTime.UtcNow : null;
            existing.UpdatedAt = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync();
        return (true, "Progress updated.");
    }

    public async Task<LessonDetailDto> CreateLessonAsync(CreateLessonDto dto)
    {
        var lesson = new Lesson
        {
            TopicId = dto.TopicId,
            Title = dto.Title,
            TitleSi = dto.TitleSi,
            Slug = dto.Slug,
            Content = dto.Content,
            ContentSi = dto.ContentSi,
            Summary = dto.Summary,
            ThumbnailUrl = dto.ThumbnailUrl,
            IsPremium = dto.IsPremium,
            IsPublished = dto.IsPublished,
            SortOrder = dto.SortOrder,
            DurationMinutes = dto.DurationMinutes,
        };
        _db.Lessons.Add(lesson);
        await _db.SaveChangesAsync();
        return new LessonDetailDto { Id = lesson.Id, Title = lesson.Title, Slug = lesson.Slug };
    }

    public async Task<LessonDetailDto?> UpdateLessonAsync(int id, CreateLessonDto dto)
    {
        var lesson = await _db.Lessons.FindAsync(id);
        if (lesson == null) return null;
        lesson.Title = dto.Title;
        lesson.TitleSi = dto.TitleSi;
        lesson.Slug = dto.Slug;
        lesson.Content = dto.Content;
        lesson.ContentSi = dto.ContentSi;
        lesson.Summary = dto.Summary;
        lesson.ThumbnailUrl = dto.ThumbnailUrl;
        lesson.IsPremium = dto.IsPremium;
        lesson.IsPublished = dto.IsPublished;
        lesson.SortOrder = dto.SortOrder;
        lesson.DurationMinutes = dto.DurationMinutes;
        lesson.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return new LessonDetailDto { Id = lesson.Id, Title = lesson.Title, Slug = lesson.Slug };
    }

    public async Task<bool> DeleteLessonAsync(int id)
    {
        var lesson = await _db.Lessons.FindAsync(id);
        if (lesson == null) return false;
        _db.Lessons.Remove(lesson);
        await _db.SaveChangesAsync();
        return true;
    }
}
