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

            Write-Host "Generating $name..."

            $dir = Join-Path $root $name
            $apiDir = Join-Path $dir "Api\Services"; New-Item -ItemType Directory -Path $apiDir -Force | Out-Null
            $apiDir = Join-Path $dir "Api\Controllers"; New-Item -ItemType Directory -Path $apiDir -Force | Out-Null
            if ($mapper -in @("AutoMapper","Mapster")) { $apiDir = Join-Path $dir "Api\Mapping"; New-Item -ItemType Directory -Path $apiDir -Force | Out-Null }
            New-Item -ItemType Directory -Path (Join-Path $dir "Client\Controllers") -Force | Out-Null
            New-Item -ItemType Directory -Path (Join-Path $dir "Client\Models") -Force | Out-Null
            New-Item -ItemType Directory -Path (Join-Path $dir "Client\Views\Home") -Force | Out-Null
            New-Item -ItemType Directory -Path (Join-Path $dir "Client\Views\Shared") -Force | Out-Null

            $isPure = $returnType -eq "Pure"
            $dbName = "Blog_$name"
            $refClient = Join-Path $root "AutoMapper_Serilog_Return\Client"

            # --- API csproj ---
            $projRef = @"
    <ProjectReference Include="..\..\Blog.Shared\Blog.Domain\Blog.Domain.csproj" />
    <ProjectReference Include="..\..\Blog.Shared\Blog.Infrastructure\Blog.Infrastructure.csproj" />
    <ProjectReference Include="$(if($isPure){'..\..\..\Return.Pure\Return.Pure.csproj'}else{'..\..\..\Return\Return.csproj'})" />
"@
            if (!$isPure -and $logger -ne "None") { $projRef += "`n    <ProjectReference Include=`"..\..\..\Return.Logging\Return.Logging.csproj`" />" }
            if (!$isPure -and $mapper -eq "Default") { $projRef += "`n    <ProjectReference Include=`"..\..\..\Return.Map\Return.Map.csproj`" />" }

            $pkgRef = '    <PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="8.0.2" />'
            if ($mapper -eq "AutoMapper") { $pkgRef += "`n" + '    <PackageReference Include="AutoMapper" Version="13.0.1" />' }
            if ($mapper -eq "Mapster") { $pkgRef += "`n" + '    <PackageReference Include="Mapster" Version="7.4.0" />' }
            if ($logger -eq "Serilog") { $pkgRef += "`n" + '    <PackageReference Include="Serilog.AspNetCore" Version="8.0.1" />' }

            $csproj = @"
<Project Sdk="Microsoft.NET.Sdk.Web">
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>
  <ItemGroup>
$pkgRef
  </ItemGroup>
  <ItemGroup>
$projRef
  </ItemGroup>
</Project>
"@
            Set-Content -Path (Join-Path $dir "Api\Api.csproj") -Value $csproj.Trim() -Encoding UTF8

            # --- Mapping profile ---
            if ($mapper -eq "AutoMapper") {
                $profile = @"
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
"@
                Set-Content -Path (Join-Path $dir "Api\Mapping\BlogProfile.cs") -Value $profile -Encoding UTF8
            }

            # --- BlogService ---
            $svcFile = Join-Path $dir "Api\Services\BlogService.cs"
            if ($isPure) {
                $logField = if ($logger -ne "None") { "`n    private readonly ILogger<BlogService> _logger;" } else { "" }
                $logParam = if ($logger -ne "None") { ", ILogger<BlogService> logger" } else { "" }
                $logAssign = if ($logger -ne "None") { "`n        _logger = logger;" } else { "" }
                $logInfo = if ($logger -ne "None") { "`n            _logger.LogInformation(""{Count} blogs retrieved"", dtos.Count);" } else { "" }
                $logErr = if ($logger -ne "None") { "`n            _logger.LogError(ex, ""GetAll failed"");" } else { "" }
                $logInfoAdd = if ($logger -ne "None") { "`n            _logger.LogInformation(""Blog {Id} created"", created.Id);" } else { "" }
                $logErrAdd = if ($logger -ne "None") { "`n            _logger.LogError(ex, ""Add failed"");" } else { "" }
                $logInfoDel = if ($logger -ne "None") { "`n            _logger.LogInformation(""Blog {Id} deleted"", id);" } else { "" }
                $logErrDel = if ($logger -ne "None") { "`n            _logger.LogError(ex, ""Delete failed for {Id}"", id);" } else { "" }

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
                $mapperField = if ($mapper -eq "AutoMapper") { "`n    private readonly IMapper _mapper;" } else { "" }
                $mapperParam = if ($mapper -eq "AutoMapper") { ", IMapper mapper" } else { "" }
                $mapperAssign = if ($mapper -eq "AutoMapper") { "`n        _mapper = mapper;" } else { "" }

                $svc = @"
using Blog.Domain.DTOs;
using Blog.Domain.Interfaces;
using Pure.Concrete;$(if ($logger -ne "None") { "`nusing Microsoft.Extensions.Logging;" })$(if ($mapper -eq "AutoMapper") { "`nusing AutoMapper;" })

namespace Api.Services;

public interface IBlogService
{
    SuccessReturn<List<BlogDto>> GetAll();
    ReturnBase<BlogDto> GetById(int id);
    ReturnBase<BlogDto> Add(AddBlogRequest request);
    SuccessReturn Delete(int id);
}

public class BlogService : IBlogService
{
    private readonly IBlogRepository _repo;$mapperField$logField

    public BlogService(IBlogRepository repo$mapperParam$logParam)
    {
        _repo = repo;$mapperAssign$logAssign
    }

    public SuccessReturn<List<BlogDto>> GetAll()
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

    public ReturnBase<BlogDto> GetById(int id)
    {
        try
        {
            var blog = _repo.GetById(id);
            if (blog is null) return new ErrorReturn<BlogDto>($"Blog {id} not found");
            return new SuccessReturn<BlogDto>($mapOne);
        }
        catch (Exception ex)
        {$logErr
            return new ErrorReturn<BlogDto>(ex.Message);
        }
    }

    public ReturnBase<BlogDto> Add(AddBlogRequest request)
    {
        try
        {
            var blog = $mapReq
            var created = _repo.Add(blog);
            var dto = $(switch($mapper) { "AutoMapper" { "_mapper.Map<BlogDto>(created)" } "Mapster" { "created.Adapt<BlogDto>()" } "Default" { "new BlogDto { Id = created.Id, Title = created.Title, Content = created.Content, Author = created.Author, CreatedAt = created.CreatedAt }" } })
$logInfoAdd
            return new SuccessReturn<BlogDto>(dto);
        }
        catch (Exception ex)
        {$logErrAdd
            return new ErrorReturn<BlogDto>(ex.Message);
        }
    }

    public SuccessReturn Delete(int id)
    {
        try
        {
            var deleted = _repo.Delete(id);
            if (!deleted) return new SuccessReturn(false, $"Blog {id} not found");$logInfoDel
            return new SuccessReturn("Blog deleted");
        }
        catch (Exception ex)
        {$logErrDel
            throw;
        }
    }
}
"@
            } else {
                $mapperField = if ($mapper -eq "AutoMapper") { "`n    private readonly IMapper _mapper;" } else { "" }
                $mapperParam = if ($mapper -eq "AutoMapper") { ", IMapper mapper" } else { "" }
                $mapperAssign = if ($mapper -eq "AutoMapper") { "`n        _mapper = mapper;" } else { "" }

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

                $svc = @"
using Blog.Domain.DTOs;
using Blog.Domain.Interfaces;
using Return.Abstract;
using Return.Factory;$(if ($mapper -eq "AutoMapper") { "`nusing AutoMapper;" })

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
            }
            Set-Content -Path $svcFile -Value $svc.Trim() -Encoding UTF8

            # --- Controller ---
            if ($isPure) {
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
    public IActionResult GetAll() => Ok(new { status = true, data = _svc.GetAll().Data });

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
            } else {
                $ctrl = @"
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
"@
            }
            Set-Content -Path (Join-Path $dir "Api\Controllers\BlogController.cs") -Value $ctrl.Trim() -Encoding UTF8

            # --- Program.cs ---
            $usings = "using Api.Services;`nusing Blog.Domain.Interfaces;`nusing Blog.Infrastructure;`nusing Microsoft.EntityFrameworkCore;"
            if ($mapper -eq "AutoMapper") { $usings += "`nusing Api.Mapping;" }
            if ($logger -eq "Serilog") { $usings += "`nusing Serilog;" }
            if (!$isPure -and $logger -ne "None") { $usings += "`nusing Return.Logging;" }

            $serilogInit = if ($logger -eq "Serilog") { "`nLog.Logger = new LoggerConfiguration().WriteTo.Console().CreateLogger();`n" } else { "" }
            $serilogHost = if ($logger -eq "Serilog") { "`nbuilder.Host.UseSerilog();" } else { "" }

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
            Set-Content -Path (Join-Path $dir "Api\Program.cs") -Value $prog.Trim() -Encoding UTF8

            # --- Client ---
            $clientCsproj = @"
<Project Sdk="Microsoft.NET.Sdk.Web">
  <PropertyGroup>
    <TargetFramework>net8.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>
  <ItemGroup>
    <ProjectReference Include="..\..\..\Return\Return.csproj" />
  </ItemGroup>
</Project>
"@
            Set-Content -Path (Join-Path $dir "Client\Client.csproj") -Value $clientCsproj.Trim() -Encoding UTF8

            $clientProg = @"
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient();
var app = builder.Build();
app.UseStaticFiles();
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
app.Run("http://localhost:$clientPort");
"@
            Set-Content -Path (Join-Path $dir "Client\Program.cs") -Value $clientProg.Trim() -Encoding UTF8

            # Copy client files from reference
            Copy-Item (Join-Path $refClient "Models\BlogViewModel.cs") (Join-Path $dir "Client\Models\BlogViewModel.cs") -Force
            Copy-Item (Join-Path $refClient "Controllers\HomeController.cs") (Join-Path $dir "Client\Controllers\HomeController.cs") -Force
            Copy-Item (Join-Path $refClient "Views\Home\Index.cshtml") (Join-Path $dir "Client\Views\Home\Index.cshtml") -Force
            Copy-Item (Join-Path $refClient "Views\Home\Detail.cshtml") (Join-Path $dir "Client\Views\Home\Detail.cshtml") -Force
            Copy-Item (Join-Path $refClient "Views\Home\Add.cshtml") (Join-Path $dir "Client\Views\Home\Add.cshtml") -Force

            $layout = Get-Content (Join-Path $refClient "Views\Shared\_Layout.cshtml") -Raw
            $layout = $layout -replace "AutoMapper_Serilog_Return", $name
            Set-Content -Path (Join-Path $dir "Client\Views\Shared\_Layout.cshtml") -Value $layout -Encoding UTF8

            $port++
            $clientPort++
        }
    }
}

Write-Host "Done! Generated 17 variants."
