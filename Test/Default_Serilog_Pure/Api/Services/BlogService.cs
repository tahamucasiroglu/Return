using Blog.Domain.DTOs;
using Blog.Domain.Interfaces;
using Return.Pure.Concrete;
using Return.Pure.Abstract;
using Microsoft.Extensions.Logging;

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
    private readonly ILogger<BlogService> _logger;

    public BlogService(IBlogRepository repo, ILogger<BlogService> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    public IReturn<List<BlogDto>> GetAll()
    {
        try
        {
            var blogs = _repo.GetAll();
            var dtos = blogs.Select(b => new BlogDto { Id = b.Id, Title = b.Title, Content = b.Content, Author = b.Author, CreatedAt = b.CreatedAt }).ToList();
            _logger.LogInformation("{Count} blogs retrieved", dtos.Count);
            return new SuccessReturn<List<BlogDto>>(dtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "GetAll failed");
            throw;
        }
    }

    public IReturn<BlogDto> GetById(int id)
    {
        try
        {
            var blog = _repo.GetById(id);
            if (blog is null) return new ErrorReturn<BlogDto>(default, $"Blog {id} not found");
            return new SuccessReturn<BlogDto>(new BlogDto { Id = blog.Id, Title = blog.Title, Content = blog.Content, Author = blog.Author, CreatedAt = blog.CreatedAt });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "GetAll failed");
            return new ErrorReturn<BlogDto>(default, ex.Message);
        }
    }

    public IReturn<BlogDto> Add(AddBlogRequest request)
    {
        try
        {
            var blog = new Blog.Domain.Entities.Blog { Title = request.Title, Content = request.Content, Author = request.Author };
            var created = _repo.Add(blog);
            var dto = new BlogDto { Id = created.Id, Title = created.Title, Content = created.Content, Author = created.Author, CreatedAt = created.CreatedAt };
            _logger.LogInformation("Blog {Id} created", created.Id);
            return new SuccessReturn<BlogDto>(dto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Add failed");
            return new ErrorReturn<BlogDto>(default, ex.Message);
        }
    }

    public IReturn Delete(int id)
    {
        try
        {
            var deleted = _repo.Delete(id);
            if (!deleted) return new ErrorReturn($"Blog {id} not found");
            _logger.LogInformation("Blog {Id} deleted", id);
            return new SuccessReturn("Blog deleted");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Delete failed for {Id}", id);
            throw;
        }
    }
}
