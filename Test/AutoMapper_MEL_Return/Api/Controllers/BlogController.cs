using Api.Services;
using Blog.Domain.DTOs;
using Microsoft.AspNetCore.Mvc;
using Return.Extensions;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BlogController : ControllerBase
{
    private readonly IBlogService _svc;
    public BlogController(IBlogService svc) => _svc = svc;

    [HttpGet]
    public IActionResult GetAll() => Ok(_svc.GetAll().ToResponse());

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var r = _svc.GetById(id);
        return r.Status ? Ok(r.ToResponse()) : NotFound(r.ToResponse());
    }

    [HttpPost]
    public IActionResult Add([FromBody] AddBlogRequest req)
    {
        var r = _svc.Add(req);
        return r.Status ? Ok(r.ToResponse()) : BadRequest(r.ToResponse());
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var r = _svc.Delete(id);
        return r.Status ? Ok(r.ToResponse()) : NotFound(r.ToResponse());
    }
}
