namespace CreoliveDigital.Application.DTOs.Admin;

public class AdminStatsDto
{
    public int TotalUsers { get; set; }
    public int TotalTopics { get; set; }
    public int TotalLessons { get; set; }
    public int TotalBlogPosts { get; set; }
    public int TotalPendingPosts { get; set; }
    public int TotalPendingComments { get; set; }
    public int TotalTools { get; set; }
    public int TotalActiveSubscriptions { get; set; }
}

public class AdminUserDto
{
    public string Id { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool IsEmailVerified { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsActive { get; set; } = true;
}

public class UpdateUserRoleDto
{
    public string Role { get; set; } = string.Empty;
}
