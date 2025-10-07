using EcommerceApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;

public class ProductController : Controller
{

    private readonly HttpClient _httpClient;


    public ProductController()
    {
        _httpClient = new HttpClient();
        _httpClient.BaseAddress = new Uri("https://localhost:7127/"); // Replace with your API URL
    }

    // List all products
    public async Task<IActionResult> Index()
    {
        var viewModel = new ProductCategoryViewModel();

        var categories = await LoadCategories();
        ViewBag.Categories = new SelectList(categories, "CategoryID", "CategoryName");

        // Load Categories
        viewModel.Categories = await LoadCategories();

        try
        {
            HttpResponseMessage response = await _httpClient.GetAsync("api/product");

            if (response.IsSuccessStatusCode)
            {
                string jsonData = await response.Content.ReadAsStringAsync();
                viewModel.Products = JsonConvert.DeserializeObject<List<Product>>(jsonData);
            }
            else
            {
                TempData["Error"] = "Failed to load products.";
            }
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Error: " + ex.Message;
        }

        // ✅ Return the ViewModel instead of just products
        return View(viewModel);
    }


    // Load categories from API
    private async Task<List<Category>> LoadCategories()
    {
        var categories = new List<Category>();

        try
        {
            HttpResponseMessage response = await _httpClient.GetAsync("api/category");

            if (response.IsSuccessStatusCode)
            {
                string json = await response.Content.ReadAsStringAsync();
                categories = JsonConvert.DeserializeObject<List<Category>>(json);
            }
            else
            {
                Console.WriteLine($"API Error: {response.StatusCode}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error calling API: {ex.Message}");
        }

        return categories;
    }

    // Show Create form
    public async Task<IActionResult> Create()
    {
        var categories = await LoadCategories();
        ViewBag.Categories = new SelectList(categories, "CategoryID", "CategoryName");
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromForm] Product model)
    {
        string imageURlpath = null;

        if (model.ImageFile != null && model.ImageFile.Length > 0)
        {
            var extension = Path.GetExtension(model.ImageFile.FileName).ToLower();
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };

            if (!allowedExtensions.Contains(extension))
            {
                ModelState.AddModelError("ImageFile", "Only image files are allowed.");
                return View(model);
            }

            var directoryPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");
            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }

            var fileName = Guid.NewGuid().ToString() + extension;
            var filePath = Path.Combine(directoryPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await model.ImageFile.CopyToAsync(stream);
            }

            imageURlpath = "/images/" + fileName;
        }

        using (var form = new MultipartFormDataContent())
        {
            form.Add(new StringContent(model.Name ?? ""), "Name");
            form.Add(new StringContent(model.Description ?? ""), "Description");
            form.Add(new StringContent(model.Price.ToString()), "Price");
            form.Add(new StringContent(model.StockQty.ToString()), "StockQty");
            form.Add(new StringContent(model.CategoryID.ToString()), "CategoryID");
            form.Add(new StringContent(imageURlpath ?? ""), "ImageUrl");

            var response = await _httpClient.PostAsync("api/Product/UploadProduct", form);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Product added successfully!";
                return RedirectToAction("Index");
            }
        }

        ModelState.AddModelError("", "API Error - Failed to save product.");
        return View(model);
    }




    public async Task<IActionResult> ProductsByCategory(int id)
    {
        var products = new List<Product>();
        string categoryName = "Products";  // Default fallback

        // ✅ Fetch category name
        var categories = await LoadCategories();
        var selectedCategory = categories.FirstOrDefault(c => c.CategoryID == id);
        if (selectedCategory != null)
        {
            categoryName = selectedCategory.CategoryName;
        }

        // ✅ Fetch products by category
        HttpResponseMessage response = await _httpClient.GetAsync($"api/category/GetProductsByCategory/{id}");
        if (response.IsSuccessStatusCode)
        {
            string jsondata = await response.Content.ReadAsStringAsync();
            products = JsonConvert.DeserializeObject<List<Product>>(jsondata);
        }
        else
        {
            TempData["error"] = "Failed to load products.";
        }

        ViewBag.CategoryName = categoryName;

        return View(products);
    }

    public async Task<IActionResult> ProductView(int id)
    {
        var role = HttpContext.Session.GetString("UserRole");
        var userid = HttpContext.Session.GetString("UserID");

        Product product = null;
        try
        {

            HttpResponseMessage response = await _httpClient.GetAsync($"api/Product/ProductView/{id}");

            if (response.IsSuccessStatusCode)
            {
                string jsondata = await response.Content.ReadAsStringAsync();
                product = JsonConvert.DeserializeObject<Product>(jsondata);
            }
            else
            {
                TempData["Error"] = "Failed to load product.";
                return RedirectToAction("Index");
            }
        }
        catch (Exception)
        {
            TempData["Error"] = "Error occurred while loading product.";
            return RedirectToAction("Index");
        }

        return View(product);   // ⬅️ Pass single product to view
    }
    
    



}
