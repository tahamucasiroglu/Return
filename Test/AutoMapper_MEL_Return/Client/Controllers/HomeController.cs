using System.Text.Json;
using Client.Models;
using Microsoft.AspNetCore.Mvc;

namespace Client.Controllers;

public class HomeController : Controller
{
    private readonly HttpClient _http;
    private readonly string _apiBase = "http://localhost:5001/api/blog";

    public HomeController(HttpClient http) => _http = http;

    public async Task<IActionResult> Index()
    {
        var vm = new BlogListViewModel();
        try
        {
            var json = await _http.GetStringAsync(_apiBase);
            var resp = JsonSerializer.Deserialize<JsonElement>(json);
            if (resp.TryGetProperty("status", out var status) && status.GetBoolean())
            {
                var data = resp.GetProperty("data");
                vm.Blogs = JsonSerializer.Deserialize<List<BlogViewModel>>(data.GetRawText(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();
            }
            else
            {
                vm.Error = resp.TryGetProperty("message", out var msg) ? msg.GetString() : "Error";
            }
        }
        catch (Exception ex)
        {
            vm.Error = $"API error: {ex.Message}";
        }
        return View(vm);
    }

    public async Task<IActionResult> Detail(int id)
    {
        try
        {
            var json = await _http.GetStringAsync($"{_apiBase}/{id}");
            var resp = JsonSerializer.Deserialize<JsonElement>(json);
            if (resp.TryGetProperty("status", out var status) && status.GetBoolean())
            {
                var data = resp.GetProperty("data");
                var blog = JsonSerializer.Deserialize<BlogViewModel>(data.GetRawText(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                return View(blog);
            }
        }
        catch { }
        return RedirectToAction("Index");
    }

    [HttpGet]
    public IActionResult Add() => View(new AddBlogViewModel());

    [HttpPost]
    public async Task<IActionResult> Add(AddBlogViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);
        try
        {
            var payload = new { vm.Title, vm.Content, vm.Author };
            var content = new StringContent(JsonSerializer.Serialize(payload), System.Text.Encoding.UTF8, "application/json");
            var response = await _http.PostAsync(_apiBase, content);
            var json = await response.Content.ReadAsStringAsync();
            var resp = JsonSerializer.Deserialize<JsonElement>(json);
            if (resp.TryGetProperty("status", out var status) && status.GetBoolean())
            {
                vm.Success = "Blog created!";
                vm.Title = vm.Content = vm.Author = string.Empty;
            }
            else
            {
                vm.Error = resp.TryGetProperty("message", out var msg) ? msg.GetString() : "Error";
            }
        }
        catch (Exception ex)
        {
            vm.Error = $"API error: {ex.Message}";
        }
        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        await _http.DeleteAsync($"{_apiBase}/{id}");
        return RedirectToAction("Index");
    }
}
