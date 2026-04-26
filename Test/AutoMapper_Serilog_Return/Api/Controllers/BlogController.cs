using Api.Services;
using Blog.Domain.DTOs;
using Microsoft.AspNetCore.Mvc;
using Return.Abstract;
using Return.Extensions;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BlogController : ControllerBase
{
    private readonly IBlogService _blogService;

    public BlogController(IBlogService blogService) => _blogService = blogService;

    [HttpGet]
    public IActionResult GetAll() => Ok(_blogService.GetAll().ToResponse());

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var result = _blogService.GetById(id);
        return result.Status ? Ok(result.ToResponse()) : NotFound(result.ToResponse());
    }

    [HttpPost]
    public IActionResult Add([FromBody] AddBlogRequest request)
    {
        var result = _blogService.Add(request);
        return result.Status ? Ok(result.ToResponse()) : BadRequest(result.ToResponse());
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var result = _blogService.Delete(id);
        return result.Status ? Ok(result.ToResponse()) : NotFound(result.ToResponse());
    }
}
