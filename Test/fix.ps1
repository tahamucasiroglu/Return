$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $MyInvocation.MyCommand.Path

$mappers = @("AutoMapper", "Mapster", "Default")
$loggers = @("Serilog", "MEL", "None")
$returnTypes = @("Return", "Pure")

$port = 5002
$clientPort = 3002

foreach ($mapper in $mappers) {
    foreach ($logger in $loggers) {
        foreach ($returnType in $returnTypes) {
            $name = "${mapper}_${logger}_${returnType}"
            if ($name -eq "AutoMapper_Serilog_Return") { continue }

            $dir = Join-Path $root $name
            $isPure = $returnType -eq "Pure"
            $dbName = "Blog_$name"

            $svcFile = Join-Path $dir "Api\Services\BlogService.cs"
            $ctrlFile = Join-Path $dir "Api\Controllers\BlogController.cs"
            $progFile = Join-Path $dir "Api\Program.cs"

            # Build mapper snippets
            $mapList = switch($mapper) {
                "AutoMapper" { "_mapper.Map<List<BlogDto>>(blogs);" }
                "Mapster" { "blogs.Adapt<List<BlogDto>>();" }
                "Default" { "blogs.Select(b => new BlogDto { Id = b.Id, Title = b.Title, Content = b.Content, Author = b.Author, CreatedAt = b.CreatedAt }).ToList();" }
            }
            $mapOne = switch($mapper) {
                "AutoMapper" { "_mapper.Map<BlogDto>(blog)" }
                "Mapster" { "blog.Adapt<BlogDto>()" }
                "Default" { "new BlogDto { Id = blog.Id, Title = blog.Title, Content = blog.Content, Author = blog.Author, CreatedAt = blog.CreatedAt }" }
            }
            $mapReq = switch($mapper) {
                "AutoMapper" { "_mapper.Map<Blog.Domain.Entities.Blog>(request);" }
                "Mapster" { "request.Adapt<Blog.Domain.Entities.Blog>();" }
                "Default" { "new Blog.Domain.Entities.Blog { Title = request.Title, Content = request.Content, Author = request.Author };" }
            }
            $mapCreatedDto = switch($mapper) {
                "AutoMapper" { "_mapper.Map<BlogDto>(created)" }
                "Mapster" { "created.Adapt<BlogDto>()" }
                "Default" { "new BlogDto { Id = created.Id, Title = created.Title, Content = created.Content, Author = created.Author, CreatedAt = created.CreatedAt }" }
            }
            $mapperField = if ($mapper -eq "AutoMapper") { "`n    private readonly IMapper _mapper;" } else { "" }
            $mapperParam = if ($mapper -eq "AutoMapper") { ", IMapper mapper" } else { "" }
            $mapperAssign = if ($mapper -eq "AutoMapper") { "`n        _mapper = mapper;" } else { "" }

            if ($isPure) {
                # --- Pure BlogService ---
                $logField = if ($logger -ne "None") { "`n    private readonly ILogger<BlogService> _logger;" } else { "" }
                $logParam = if ($logger -ne "None") { ", ILogger<BlogService> logger" } else { "" }
                $logAssign = if ($logger -ne "None") { "`n        _logger = logger;" } else { "" }
                $logInfo = if ($logger -ne "None") { "`n            _logger.LogInformation(""{Count} blogs retrieved"", dtos.Count);" } else { "" }
                $logErr = if ($logger -ne "None") { "`n            _logger.LogError(ex, ""GetAll failed"");" } else { "" }
                $logInfoAdd = if ($logger -ne "None") { "`n            _logger.LogInformation(""Blog {Id} created"", created.Id);" } else { "" }
                $logErrAdd = if ($logger -ne "None") { "`n            _logger.LogError(ex, ""Add failed"");" } else { "" }
                $logInfoDel = if ($logger -ne "None") { "`n            _logger.LogInformation(""Blog {Id} deleted"", id);" } else { "" }
                $logErrDel = if ($logger -ne "None") { "`n            _logger.LogError(ex, ""Delete failed for {Id}"", id);" } else { "" }

                $extraUsings = ""
                if ($logger -ne "None") { $extraUsings += "`nusing Microsoft.Extensions.Logging;" }
                if ($mapper -eq "AutoMapper") { $extraUsings += "`nusing AutoMapper;" }
                if ($mapper -eq "Mapster") { $extraUsings += "`nusing Mapster;" }

                $svc = @"
using Blog.Domain.DTOs;
using Blog.Domain.Interfaces;
using Return.Pure.Concrete;
using Return.Pure.Abstract;$extraUsings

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
    private readonly IBlogRepository _repo;$mapperField$logField

    public BlogService(IBlogRepository repo$mapperParam$logParam)
    {
        _repo = repo;$mapperAssign$logAssign
    }

    public IReturn<List<BlogDto>> GetAll()
    {
        try
        {
            var blogs = _repo.GetAll();
            var dtos = $mapList$logInfo
            return new SuccessReturn<List<BlogDto>>(dtos);
        }
        catch (Exception ex)
        {$logErr
            throw;
        }
    }

    public IReturn<BlogDto> GetById(int id)
    {
        try
        {
            var blog = _repo.GetById(id);
            if (blog is null) return new ErrorReturn<BlogDto>(default, $"Blog {id} not found");
            return new SuccessReturn<BlogDto>($mapOne);
        }
        catch (Exception ex)
        {$logErr
            return new ErrorReturn<BlogDto>(default, ex.Message);
        }
    }

    public IReturn<BlogDto> Add(AddBlogRequest request)
    {
        try
        {
            var blog = $mapReq
            var created = _repo.Add(blog);
            var dto = $mapCreatedDto;$logInfoAdd
            return new SuccessReturn<BlogDto>(dto);
        }
        catch (Exception ex)
        {$logErrAdd
            return new ErrorReturn<BlogDto>(default, ex.Message);
        }
    }

    public IReturn Delete(int id)
    {
        try
        {
            var deleted = _repo.Delete(id);
            if (!deleted) return new ErrorReturn($"Blog {id} not found");$logInfoDel
            return new SuccessReturn("Blog deleted");
        }
        catch (Exception ex)
        {$logErrDel
            throw;
        }
    }
}
"@
                Set-Content -Path $svcFile -Value $svc.Trim() -Encoding UTF8

                # --- Pure Controller ---
                $ctrl = @"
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
"@
                Set-Content -Path $ctrlFile -Value $ctrl.Trim() -Encoding UTF8

            } else {
                # --- Full Return BlogService ---
                $extraUsings = ""
                if ($mapper -eq "AutoMapper") { $extraUsings += "`nusing AutoMapper;" }
                if ($mapper -eq "Mapster") { $extraUsings += "`nusing Mapster;" }

                $svc = @"
using Blog.Domain.DTOs;
using Blog.Domain.Interfaces;
using Return.Abstract;
using Return.Factory;$extraUsings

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
    private readonly IBlogRepository _repo;$mapperField

    public BlogService(IBlogRepository repo$mapperParam)
    {
        _repo = repo;$mapperAssign
    }

    public IReturn<List<BlogDto>> GetAll()
    {
        var blogs = _repo.GetAll();
        var dtos = $mapList
        return Result.Ok(dtos);
    }

    public IReturn<BlogDto> GetById(int id)
    {
        var blog = _repo.GetById(id);
        if (blog is null) return Result.Fail<BlogDto>($"Blog {id} not found");
        return Result.Ok($mapOne);
    }

    public IReturn<BlogDto> Add(AddBlogRequest request)
    {
        var blog = $mapReq
        var created = _repo.Add(blog);
        return Result.Ok($mapOne, "Blog created");
    }

    public IReturn Delete(int id)
    {
        var deleted = _repo.Delete(id);
        if (!deleted) return Result.Fail($"Blog {id} not found");
        return Result.Ok("Blog deleted");
    }
}
"@
                Set-Content -Path $svcFile -Value $svc.Trim() -Encoding UTF8
            }

            # --- Fix Program.cs ---
            $usings = "using Api.Services;"
            $usings += "`nusing Blog.Domain.Interfaces;"
            $usings += "`nusing Blog.Infrastructure;"
            $usings += "`nusing Microsoft.EntityFrameworkCore;"
            if ($mapper -eq "AutoMapper") { $usings += "`nusing Api.Mapping;" }
            if ($logger -eq "Serilog") { $usings += "`nusing Serilog;" }
            if (!$isPure -and $logger -ne "None") { $usings += "`nusing Return.Logging;" }
            if (!$isPure -and $mapper -eq "Default") { $usings += "`nusing Return.Map.DependencyInjection;" }

            $serilogInit = ""
            $serilogHost = ""
            if ($logger -eq "Serilog") {
                $serilogInit = "`nLog.Logger = new LoggerConfiguration().WriteTo.Console().CreateLogger();"
                $serilogHost = "`nbuilder.Host.UseSerilog();"
            }

            $mapperDI = switch($mapper) {
                "AutoMapper" { "`nbuilder.Services.AddAutoMapper(typeof(BlogProfile));" }
                "Mapster" { "" }
                "Default" { if (!$isPure) { "`nbuilder.Services.AddReturnMapper();" } else { "" } }
            }

            $loggingDI = if (!$isPure -and $logger -ne "None") { "`nbuilder.Services.AddReturnLogging();" } else { "" }

            $prog = @"
$usings
$serilogInit

var builder = WebApplication.CreateBuilder(args);$serilogHost

builder.Services.AddControllers();
builder.Services.AddDbContext<BlogDbContext>(opt =>
    opt.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=$dbName;Trusted_Connection=True;"));
builder.Services.AddScoped<IBlogRepository, BlogRepository>();$mapperDI
builder.Services.AddScoped<IBlogService, BlogService>();$loggingDI

var app = builder.Build();
app.MapControllers();
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<BlogDbContext>().Database.EnsureCreated();
}
app.Run("http://localhost:$port");
"@
            Set-Content -Path $progFile -Value $prog.Trim() -Encoding UTF8

            $port++
            $clientPort++
        }
    }
}

Write-Host "All 17 variants fixed."
