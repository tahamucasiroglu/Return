using BlogEntity = Blog.Domain.Entities.Blog;
using Blog.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Blog.Infrastructure;

public class BlogRepository : IBlogRepository
{
    private readonly BlogDbContext _db;

    public BlogRepository(BlogDbContext db) => _db = db;

    public List<BlogEntity> GetAll() => _db.Blogs.OrderByDescending(b => b.CreatedAt).ToList();

    public BlogEntity? GetById(int id) => _db.Blogs.Find(id);

    public BlogEntity Add(BlogEntity blog)
    {
        _db.Blogs.Add(blog);
        _db.SaveChanges();
        return blog;
    }

    public bool Delete(int id)
    {
        var blog = _db.Blogs.Find(id);
        if (blog is null) return false;
        _db.Blogs.Remove(blog);
        _db.SaveChanges();
        return true;
    }
}
