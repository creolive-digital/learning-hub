using CreoliveDigital.Application.DTOs.Learn;

namespace CreoliveDigital.Application.Interfaces;

public interface ITopicService
{
    Task<IEnumerable<TopicDto>> GetAllTopicsAsync(string? userId = null, string? language = null);
    Task<TopicDetailDto?> GetTopicBySlugAsync(string slug, string? userId = null);
    Task<TopicDto> CreateTopicAsync(CreateTopicDto dto);
    Task<TopicDto?> UpdateTopicAsync(int id, CreateTopicDto dto);
    Task<bool> DeleteTopicAsync(int id);
}

public interface ILessonService
{
    Task<LessonDetailDto?> GetLessonBySlugAsync(string slug, string? userId = null);
    Task<(bool Success, string Message)> TrackProgressAsync(string userId, ProgressUpsertDto dto);
    Task<LessonDetailDto> CreateLessonAsync(CreateLessonDto dto);
    Task<LessonDetailDto?> UpdateLessonAsync(int id, CreateLessonDto dto);
    Task<bool> DeleteLessonAsync(int id);
}
