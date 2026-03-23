using CreoliveDigital.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CreoliveDigital.Infrastructure.Persistence;

public class AppDbContext : IdentityDbContext<AppUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // ── DbSets ────────────────────────────────────────────────────────────────
    public DbSet<Topic> Topics => Set<Topic>();
    public DbSet<Lesson> Lessons => Set<Lesson>();
    public DbSet<LessonProgress> LessonProgresses => Set<LessonProgress>();
    public DbSet<BlogPost> BlogPosts => Set<BlogPost>();
    public DbSet<BlogCategory> BlogCategories => Set<BlogCategory>();
    public DbSet<BlogTag> BlogTags => Set<BlogTag>();
    public DbSet<BlogReadHistory> BlogReadHistories => Set<BlogReadHistory>();
    public DbSet<Comment> Comments => Set<Comment>();
    public DbSet<Tool> Tools => Set<Tool>();
    public DbSet<Subscription> Subscriptions => Set<Subscription>();
    public DbSet<ContributorApplication> ContributorApplications => Set<ContributorApplication>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // ── Rename Identity tables ────────────────────────────────────────────
        builder.Entity<AppUser>().ToTable("Users");
        builder.Entity<IdentityRole>().ToTable("Roles");
        builder.Entity<IdentityUserRole<string>>().ToTable("UserRoles");
        builder.Entity<IdentityUserClaim<string>>().ToTable("UserClaims");
        builder.Entity<IdentityUserLogin<string>>().ToTable("UserLogins");
        builder.Entity<IdentityRoleClaim<string>>().ToTable("RoleClaims");
        builder.Entity<IdentityUserToken<string>>().ToTable("UserTokens");

        // ── Topic ─────────────────────────────────────────────────────────────
        builder.Entity<Topic>(e =>
        {
            e.HasIndex(t => t.Slug).IsUnique();
            e.Property(t => t.Title).HasMaxLength(200);
            e.Property(t => t.Slug).HasMaxLength(250);
        });

        // ── Lesson ────────────────────────────────────────────────────────────
        builder.Entity<Lesson>(e =>
        {
            e.HasIndex(l => l.Slug).IsUnique();
            e.Property(l => l.Title).HasMaxLength(300);
            e.HasOne(l => l.Topic).WithMany(t => t.Lessons).HasForeignKey(l => l.TopicId);
        });

        // ── BlogPost ──────────────────────────────────────────────────────────
        builder.Entity<BlogPost>(e =>
        {
            e.HasIndex(b => b.Slug).IsUnique();
            e.Property(b => b.Title).HasMaxLength(300);
            e.HasOne(b => b.Author).WithMany(u => u.BlogPosts).HasForeignKey(b => b.AuthorId);
            e.HasMany(b => b.Categories).WithMany(c => c.Posts).UsingEntity("BlogPostCategories");
            e.HasMany(b => b.Tags).WithMany(t => t.Posts).UsingEntity("BlogPostTags");
        });

        // ── Comment ───────────────────────────────────────────────────────────
        builder.Entity<Comment>(e =>
        {
            e.HasOne(c => c.Author).WithMany(u => u.Comments).HasForeignKey(c => c.AuthorId);
            e.HasOne(c => c.ParentComment).WithMany(c => c.Replies).HasForeignKey(c => c.ParentCommentId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(c => c.BlogPost).WithMany(b => b.Comments).HasForeignKey(c => c.BlogPostId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(c => c.Lesson).WithMany(l => l.Comments).HasForeignKey(c => c.LessonId).OnDelete(DeleteBehavior.Restrict);
        });

        // ── Tool ──────────────────────────────────────────────────────────────
        builder.Entity<Tool>(e =>
        {
            e.HasIndex(t => t.Slug).IsUnique();
            e.Property(t => t.Name).HasMaxLength(100);
        });

        // ── Subscription ──────────────────────────────────────────────────────
        builder.Entity<Subscription>(e =>
        {
            e.HasOne(s => s.User).WithOne(u => u.Subscription).HasForeignKey<Subscription>(s => s.UserId);
            e.Property(s => s.AmountPaid).HasPrecision(18, 2);
        });

        // ── LessonProgress ────────────────────────────────────────────────────
        builder.Entity<LessonProgress>(e =>
        {
            e.HasIndex(lp => new { lp.UserId, lp.LessonId }).IsUnique();
            e.HasOne(lp => lp.User).WithMany(u => u.LessonProgresses).HasForeignKey(lp => lp.UserId);
        });

        // ── BlogReadHistory ───────────────────────────────────────────────────
        // Restrict on UserId to avoid multiple cascade paths:
        // BlogReadHistories → Users AND BlogReadHistories → BlogPosts → Users
        builder.Entity<BlogReadHistory>(e =>
        {
            e.HasOne(h => h.User).WithMany(u => u.BlogReadHistories).HasForeignKey(h => h.UserId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(h => h.BlogPost).WithMany(b => b.ReadHistories).HasForeignKey(h => h.BlogPostId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}
