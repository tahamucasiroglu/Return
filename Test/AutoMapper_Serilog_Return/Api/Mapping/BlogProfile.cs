using AutoMapper;
using BlogEntity = Blog.Domain.Entities.Blog;
using Blog.Domain.DTOs;

namespace Api.Mapping;

public class BlogProfile : Profile
{
    public BlogProfile()
    {
        CreateMap<BlogEntity, BlogDto>();
        CreateMap<AddBlogRequest, BlogEntity>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.UtcNow));
    }
}
