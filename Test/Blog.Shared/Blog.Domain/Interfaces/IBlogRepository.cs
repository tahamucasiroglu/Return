using BlogEntity = Blog.Domain.Entities.Blog;

namespace Blog.Domain.Interfaces;

public interface IBlogRepository
{
    List<BlogEntity> GetAll();
    BlogEntity? GetById(int id);
    BlogEntity Add(BlogEntity blog);
    bool Delete(int id);
}
