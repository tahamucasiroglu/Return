using Api.Services;
using Blog.Domain.Interfaces;
using Blog.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Return.Logging;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddDbContext<BlogDbContext>(opt =>
    opt.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=Blog_Mapster_MEL_Return;Trusted_Connection=True;"));
builder.Services.AddScoped<IBlogRepository, BlogRepository>();
builder.Services.AddScoped<IBlogService, BlogService>();
builder.Services.AddReturnLogging();

var app = builder.Build();
app.MapControllers();
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<BlogDbContext>().Database.EnsureCreated();
}
app.Run("http://localhost:5009");
