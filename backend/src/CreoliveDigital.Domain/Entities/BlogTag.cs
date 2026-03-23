namespace CreoliveDigital.Domain.Entities;

public class BlogTag : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public ICollection<BlogPost> Posts { get; set; } = [];
}
