using Api.Services;
using Blog.Domain.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BlogController : ControllerBase
{
    private readonly IBlogService _svc;
    public BlogController(IBlogService svc) => _svc = svc;

    [HttpGet]
    public IActionResult GetAll()
    {
        var r = _svc.GetAll();
        return Ok(new { status = true, data = r.Data });
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var r = _svc.GetById(id);
        return r.Status ? Ok(new { status = true, data = r.Data }) : NotFound(new { status = false, message = r.Message });
    }

    [HttpPost]
    public IActionResult Add([FromBody] AddBlogRequest req)
    {
        var r = _svc.Add(req);
        return r.Status ? Ok(new { status = true, data = r.Data, message = "Created" }) : BadRequest(new { status = false, message = r.Message });
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var r = _svc.Delete(id);
        return r.Status ? Ok(new { status = true, message = "Deleted" }) : NotFound(new { status = false, message = r.Message });
    }
}
