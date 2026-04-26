using Api.Mapping;
using Api.Services;
using Blog.Domain.Interfaces;
using Blog.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Return.Logging;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// EF Core — SQL Server LocalDB
builder.Services.AddDbContext<BlogDbContext>(opt =>
    opt.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=Blog_AutoMapper_Serilog_Return;Trusted_Connection=True;"));

// Repository
builder.Services.AddScoped<IBlogRepository, BlogRepository>();

// AutoMapper
builder.Services.AddAutoMapper(typeof(BlogProfile));

// Blog Service
builder.Services.AddScoped<IBlogService, BlogService>();

// Return Logging — Serilog ile otomatik log
builder.Services.AddReturnLogging();

var app = builder.Build();
app.MapControllers();

// Auto-migrate
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<BlogDbContext>();
    db.Database.EnsureCreated();
}

app.Run("http://localhost:5001");
