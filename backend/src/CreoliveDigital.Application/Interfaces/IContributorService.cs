namespace CreoliveDigital.Application.Interfaces;

public interface IContributorService
{
    Task<bool> ApplyAsync(string userId, string motivation, string? sampleWorkUrl);
    Task<IEnumerable<ContributorApplicationSummary>> GetApplicationsAsync();
    Task<bool> ReviewApplicationAsync(int applicationId, bool approve, string? adminNote, string adminUserId);
    Task<bool> PromoteToEditorAsync(string userId, string adminUserId);
}

public record ContributorApplicationSummary(
    int Id,
    string UserId,
    string UserEmail,
    string UserName,
    string Motivation,
    string? SampleWorkUrl,
    string Status,
    DateTime CreatedAt,
    string? AdminNote,
    DateTime? ReviewedAt
);
