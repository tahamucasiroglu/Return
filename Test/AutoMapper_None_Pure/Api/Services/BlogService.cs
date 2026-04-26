using Blog.Domain.DTOs;
using Blog.Domain.Interfaces;
using Return.Pure.Concrete;
using Return.Pure.Abstract;
using AutoMapper;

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
        try
        {
            var blogs = _repo.GetAll();
            var dtos = _mapper.Map<List<BlogDto>>(blogs);
            return new SuccessReturn<List<BlogDto>>(dtos);
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public IReturn<BlogDto> GetById(int id)
    {
        try
        {
            var blog = _repo.GetById(id);
            if (blog is null) return new ErrorReturn<BlogDto>(default, $"Blog {id} not found");
            return new SuccessReturn<BlogDto>(_mapper.Map<BlogDto>(blog));
        }
        catch (Exception ex)
        {
            return new ErrorReturn<BlogDto>(default, ex.Message);
        }
    }

    public IReturn<BlogDto> Add(AddBlogRequest request)
    {
        try
        {
            var blog = _mapper.Map<Blog.Domain.Entities.Blog>(request);
            var created = _repo.Add(blog);
            var dto = _mapper.Map<BlogDto>(created);
            return new SuccessReturn<BlogDto>(dto);
        }
        catch (Exception ex)
        {
            return new ErrorReturn<BlogDto>(default, ex.Message);
        }
    }

    public IReturn Delete(int id)
    {
        try
        {
            var deleted = _repo.Delete(id);
            if (!deleted) return new ErrorReturn($"Blog {id} not found");
            return new SuccessReturn("Blog deleted");
        }
        catch (Exception ex)
        {
            throw;
        }
    }
}
