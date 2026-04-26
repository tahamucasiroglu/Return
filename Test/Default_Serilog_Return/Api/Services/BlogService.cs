using Blog.Domain.DTOs;
using Blog.Domain.Interfaces;
using Return.Abstract;
using Return.Factory;

namespace Api.Services;

public interface IBlogService
{
    IReturn<List<BlogDto>> GetAll();
    IReturn<BlogDto> GetById(int id);
    IReturn<BlogDto> Add(AddBlogRequest request);
    IReturn Delete(int id);
}

public class BlogService : IBlogService
{
    private readonly IBlogRepository _repo;

    public BlogService(IBlogRepository repo)
    {
        _repo = repo;
    }

    public IReturn<List<BlogDto>> GetAll()
    {
        var blogs = _repo.GetAll();
        var dtos = blogs.Select(b => new BlogDto { Id = b.Id, Title = b.Title, Content = b.Content, Author = b.Author, CreatedAt = b.CreatedAt }).ToList();
        return Result.Ok(dtos);
    }

    public IReturn<BlogDto> GetById(int id)
    {
        var blog = _repo.GetById(id);
        if (blog is null) return Result.Fail<BlogDto>($"Blog {id} not found");
        return Result.Ok(new BlogDto { Id = blog.Id, Title = blog.Title, Content = blog.Content, Author = blog.Author, CreatedAt = blog.CreatedAt });
    }

    public IReturn<BlogDto> Add(AddBlogRequest request)
    {
        var blog = new Blog.Domain.Entities.Blog { Title = request.Title, Content = request.Content, Author = request.Author };
        var created = _repo.Add(blog);
        return Result.Ok(new BlogDto { Id = blog.Id, Title = blog.Title, Content = blog.Content, Author = blog.Author, CreatedAt = blog.CreatedAt }, "Blog created");
    }

    public IReturn Delete(int id)
    {
        var deleted = _repo.Delete(id);
        if (!deleted) return Result.Fail($"Blog {id} not found");
        return Result.Ok("Blog deleted");
    }
}
