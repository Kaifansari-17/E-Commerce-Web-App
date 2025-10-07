using EcommerceApp.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;

public class CategoryController : Controller
{
    private readonly HttpClient _httpClient;

    public CategoryController()
    {
        _httpClient = new HttpClient();
        _httpClient.BaseAddress = new Uri("https://localhost:7127/"); // 🔁 Your API base URL
    }
    public async Task<IActionResult> Index()
    {
        List<Category> categories = new List<Category>();

        try
        {
            HttpResponseMessage response = await _httpClient.GetAsync("api/Category");

            if (response.IsSuccessStatusCode)
            {
                string jsonData = await response.Content.ReadAsStringAsync();
                categories = JsonConvert.DeserializeObject<List<Category>>(jsonData);
            }
            else
            {
                TempData["Error"] = "Failed to load Category.";
            }
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Error: " + ex.Message;
        }

        return View(categories);
    }
    public IActionResult Add()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Add(Category category)
    {
        var json = JsonConvert.SerializeObject(category);
        var data = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync("api/category", data);

        if (response.IsSuccessStatusCode)
        {
            TempData["Success"] = "Category added!";
            return RedirectToAction("Index");
        }

        ModelState.AddModelError("", "Failed to add category.");
        return View(category);
    }
}
