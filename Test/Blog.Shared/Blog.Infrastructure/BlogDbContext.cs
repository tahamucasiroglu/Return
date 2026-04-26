using BlogEntity = Blog.Domain.Entities.Blog;
using Microsoft.EntityFrameworkCore;

namespace Blog.Infrastructure;

public class BlogDbContext : DbContext
{
    public DbSet<BlogEntity> Blogs => Set<BlogEntity>();

    public BlogDbContext(DbContextOptions<BlogDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BlogEntity>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Content).IsRequired();
            entity.Property(e => e.Author).HasMaxLength(100).IsRequired();
        });
    }
}
