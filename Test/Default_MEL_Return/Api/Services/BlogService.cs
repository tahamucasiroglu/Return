using Blog.Domain.DTOs;
using Blog.Domain.Interfaces;
using Return.Abstract;
using Return.Factory;
using Return.Map.Extensions;
using BlogEntity = Blog.Domain.Entities.Blog;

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
        return Result.Ok(_repo.GetAll()).Map<List<BlogEntity>, List<BlogDto>>();
    }

    public IReturn<BlogDto> GetById(int id)
    {
        var blog = _repo.GetById(id);
        if (blog is null) return Result.Fail<BlogDto>($"Blog {id} not found");
        return Result.Ok(blog).Map<BlogEntity, BlogDto>();
    }

    public IReturn<BlogDto> Add(AddBlogRequest request)
    {
        var blog = new BlogEntity { Title = request.Title, Content = request.Content, Author = request.Author };
        var created = _repo.Add(blog);
        return Result.Ok(created, "Blog created").Map<BlogEntity, BlogDto>();
    }

    public IReturn Delete(int id)
    {
        var deleted = _repo.Delete(id);
        if (!deleted) return Result.Fail($"Blog {id} not found");
        return Result.Ok("Blog deleted");
    }
}
