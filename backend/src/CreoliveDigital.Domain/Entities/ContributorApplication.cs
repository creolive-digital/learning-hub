namespace CreoliveDigital.Domain.Entities;

public enum ApplicationStatus { Pending, Approved, Rejected }

public class ContributorApplication : BaseEntity
{
    public string UserId { get; set; } = string.Empty;
    public string Motivation { get; set; } = string.Empty;
    public string? SampleWorkUrl { get; set; }
    public ApplicationStatus Status { get; set; } = ApplicationStatus.Pending;
    public string? AdminNote { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public string? ReviewedByUserId { get; set; }

    // Navigation
    public AppUser User { get; set; } = null!;
}
