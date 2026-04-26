namespace Client.Models;

public class BlogViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class BlogListViewModel
{
    public List<BlogViewModel> Blogs { get; set; } = new();
    public string? Error { get; set; }
}

public class AddBlogViewModel
{
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string? Error { get; set; }
    public string? Success { get; set; }
}
