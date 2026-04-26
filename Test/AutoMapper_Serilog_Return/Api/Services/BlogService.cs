using AutoMapper;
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
    private readonly IMapper _mapper;

    public BlogService(IBlogRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public IReturn<List<BlogDto>> GetAll()
    {
        var blogs = _repo.GetAll();
        var dtos = _mapper.Map<List<BlogDto>>(blogs);
        return Result.Ok(dtos);
    }

    public IReturn<BlogDto> GetById(int id)
    {
        var blog = _repo.GetById(id);
        if (blog is null) return Result.Fail<BlogDto>($"Blog {id} not found");
        return Result.Ok(_mapper.Map<BlogDto>(blog));
    }

    public IReturn<BlogDto> Add(AddBlogRequest request)
    {
        var blog = _mapper.Map<Blog.Domain.Entities.Blog>(request);
        var created = _repo.Add(blog);
        return Result.Ok(_mapper.Map<BlogDto>(created), "Blog created");
    }

    public IReturn Delete(int id)
    {
        var deleted = _repo.Delete(id);
        if (!deleted) return Result.Fail($"Blog {id} not found");
        return Result.Ok("Blog deleted");
    }
}
