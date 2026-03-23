namespace CreoliveDigital.Domain.Entities;

public class LessonProgress : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public int LessonId { get; set; }
    public bool IsCompleted { get; set; } = false;
    public DateTime? CompletedAt { get; set; }

    // Navigation
    public AppUser User { get; set; } = null!;
    public Lesson Lesson { get; set; } = null!;
}
