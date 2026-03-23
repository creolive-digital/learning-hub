using CreoliveDigital.Application.DTOs.Learn;
using CreoliveDigital.Application.Interfaces;
using CreoliveDigital.Domain.Entities;
using CreoliveDigital.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CreoliveDigital.Infrastructure.Services;

public class TopicService : ITopicService
{
    private readonly AppDbContext _db;

    public TopicService(AppDbContext db) => _db = db;

    public async Task<IEnumerable<TopicDto>> GetAllTopicsAsync(string? userId = null, string? language = null)
    {
        var query = _db.Topics
            .Include(t => t.Lessons.Where(l => l.IsPublished))
            .Where(t => t.IsPublished)
            .OrderBy(t => t.SortOrder)
            .AsQueryable();

        if (!string.IsNullOrEmpty(language))
            query = query.Where(t => t.Language.ToString() == language.ToUpper());

        var topics = await query.ToListAsync();

        var progressMap = new Dictionary<int, int>();
        if (userId != null)
        {
            var completedIds = await _db.LessonProgresses
                .Where(lp => lp.UserId == userId && lp.IsCompleted)
                .Select(lp => lp.LessonId)
                .ToListAsync();
            // Map topic -> completed count
            foreach (var t in topics)
            {
                var topicLessonIds = t.Lessons.Select(l => l.Id).ToHashSet();
                progressMap[t.Id] = completedIds.Count(id => topicLessonIds.Contains(id));
            }
        }

        return topics.Select(t => new TopicDto
        {
            Id = t.Id,
            Title = t.Title,
            TitleSi = t.TitleSi,
            Slug = t.Slug,
            Description = t.Description,
            DescriptionSi = t.DescriptionSi,
            CoverImageUrl = t.CoverImageUrl,
            SortOrder = t.SortOrder,
            LessonCount = t.Lessons.Count,
            CompletedLessons = progressMap.GetValueOrDefault(t.Id, 0),
            Language = t.Language.ToString(),
        });
    }

    public async Task<TopicDetailDto?> GetTopicBySlugAsync(string slug, string? userId = null)
    {
        var topic = await _db.Topics
            .Include(t => t.Lessons.Where(l => l.IsPublished))
            .FirstOrDefaultAsync(t => t.Slug == slug && t.IsPublished);

        if (topic == null) return null;

        var completedIds = new HashSet<int>();
        if (userId != null)
        {
            var ids = await _db.LessonProgresses
                .Where(lp => lp.UserId == userId && lp.IsCompleted)
                .Select(lp => lp.LessonId)
                .ToListAsync();
            completedIds = ids.ToHashSet();
        }

        var lessons = topic.Lessons.OrderBy(l => l.SortOrder).Select(l => new LessonSummaryDto
        {
            Id = l.Id,
            Title = l.Title,
            TitleSi = l.TitleSi,
            Slug = l.Slug,
            Summary = l.Summary,
            ThumbnailUrl = l.ThumbnailUrl,
            IsPremium = l.IsPremium,
            IsCompleted = completedIds.Contains(l.Id),
            SortOrder = l.SortOrder,
            DurationMinutes = l.DurationMinutes,
            Language = l.Language.ToString(),
        }).ToList();

        int progressPct = lessons.Count > 0
            ? (int)Math.Round((double)completedIds.Count(id => lessons.Any(l => l.Id == id)) / lessons.Count * 100)
            : 0;

        return new TopicDetailDto
        {
            Id = topic.Id,
            Title = topic.Title,
            TitleSi = topic.TitleSi,
            Slug = topic.Slug,
            Description = topic.Description,
            DescriptionSi = topic.DescriptionSi,
            CoverImageUrl = topic.CoverImageUrl,
            SortOrder = topic.SortOrder,
            LessonCount = lessons.Count,
            CompletedLessons = completedIds.Count(id => lessons.Any(l => l.Id == id)),
            Language = topic.Language.ToString(),
            Lessons = lessons,
            ProgressPercent = progressPct,
        };
    }

    public async Task<TopicDto> CreateTopicAsync(CreateTopicDto dto)
    {
        var topic = new Topic
        {
            Title = dto.Title,
            TitleSi = dto.TitleSi,
            Slug = dto.Slug,
            Description = dto.Description,
            DescriptionSi = dto.DescriptionSi,
            CoverImageUrl = dto.CoverImageUrl,
            SortOrder = dto.SortOrder,
            IsPublished = dto.IsPublished,
        };
        _db.Topics.Add(topic);
        await _db.SaveChangesAsync();
        return new TopicDto { Id = topic.Id, Title = topic.Title, Slug = topic.Slug };
    }

    public async Task<TopicDto?> UpdateTopicAsync(int id, CreateTopicDto dto)
    {
        var topic = await _db.Topics.FindAsync(id);
        if (topic == null) return null;
        topic.Title = dto.Title;
        topic.TitleSi = dto.TitleSi;
        topic.Slug = dto.Slug;
        topic.Description = dto.Description;
        topic.DescriptionSi = dto.DescriptionSi;
        topic.CoverImageUrl = dto.CoverImageUrl;
        topic.SortOrder = dto.SortOrder;
        topic.IsPublished = dto.IsPublished;
        topic.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return new TopicDto { Id = topic.Id, Title = topic.Title, Slug = topic.Slug };
    }

    public async Task<bool> DeleteTopicAsync(int id)
    {
        var topic = await _db.Topics.FindAsync(id);
        if (topic == null) return false;
        _db.Topics.Remove(topic);
        await _db.SaveChangesAsync();
        return true;
    }
}
