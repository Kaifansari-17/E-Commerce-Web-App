using EcommerceApp.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;

public class CartController : Controller
{
    private readonly HttpClient _httpClient;

    public CartController()
    {
        _httpClient = new HttpClient();
        _httpClient.BaseAddress = new Uri("https://localhost:7127/");  // Replace with your API URL
    }

    public async Task<IActionResult> Index()
    {
        int userId = Convert.ToInt32(HttpContext.Session.GetString("UserID"));

        List<CartItem> cartItems = new List<CartItem>();
        List<Product> products = new List<Product>();

        // 🔹 Fetch cart items from API
        var response = await _httpClient.GetAsync($"api/Cart/GetCart/{userId}");

        if (response.IsSuccessStatusCode)
        {
            string json = await response.Content.ReadAsStringAsync();
            dynamic result = JsonConvert.DeserializeObject(json);

            if (result.data != null && result.data.HasValues)
            {
                cartItems = JsonConvert.DeserializeObject<List<CartItem>>(Convert.ToString(result.data));
            }
        }
        else
        {
            TempData["Error"] = "Failed to load cart.";
        }

        // 🔹 Fetch unique products for the cart items
        products = await GetProductsByCartItems(cartItems);

        // 🔹 Prepare model
        ProductCart productCart = new ProductCart
        {
            CartItems = cartItems,
            Products = products,
           
        };

        return View(productCart);
    }

    private async Task<List<Product>> GetProductsByCartItems(List<CartItem> cartItems)
    {
        List<Product> products = new List<Product>();
        HashSet<int> fetchedProductIds = new HashSet<int>();   // To avoid duplicate API calls

        foreach (var cartItem in cartItems)
        {
            if (!fetchedProductIds.Contains(cartItem.ProductID))
            {
                var response = await _httpClient.GetAsync($"api/Product/GetProductById/{cartItem.ProductID}");

                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    var product = JsonConvert.DeserializeObject<Product>(json);

                    if (product != null)
                    {
                        products.Add(product);
                        fetchedProductIds.Add(cartItem.ProductID);
                    }
                }
            }
        }

        return products;
    }

    [HttpPost]
    public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
    {
        Product product = null;

        HttpResponseMessage productResponse = await _httpClient.GetAsync($"api/Product/ProductView/{productId}");

        if (productResponse.IsSuccessStatusCode)
        {
            string jsonData = await productResponse.Content.ReadAsStringAsync();
            dynamic result = JsonConvert.DeserializeObject(jsonData);

            
            product = JsonConvert.DeserializeObject<Product>(Convert.ToString(jsonData));
            
        }

        var userIdString = HttpContext.Session.GetString("UserID");
        if (string.IsNullOrEmpty(userIdString))
        {
            TempData["Error"] = "Please login to add items to your cart.";
            return RedirectToAction("Login", "User");
        }

        int userId = Convert.ToInt32(userIdString);

        var cartItem = new CartItem
        {
            UserID = userId,
            ProductID = productId,
            Quantity = quantity,
            Price = product?.Price ?? 0,
            Productname = product?.Name ?? "",
            Description = product?.Description ?? "",
            ImageUrl = product?.ImageUrl ?? ""
        };

        var json = JsonConvert.SerializeObject(cartItem);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync("api/Cart/AddToCart", content);

        if (response.IsSuccessStatusCode)
        {
            TempData["Success"] = "Item added to your cart.";
        }
        else
        {
            TempData["Error"] = "Failed to add item to cart.";
        }

        return RedirectToAction("Index");
    }




    public async Task<IActionResult> RemoveFromCart(int cartId)
    {
        var response = await _httpClient.DeleteAsync($"api/Cart/RemoveFromCart/{cartId}");

        if (response.IsSuccessStatusCode)
        {
            TempData["Success"] = "Item removed from cart.";
        }
        else
        {
            TempData["Error"] = "Failed to remove item.";
        }

        return RedirectToAction("Index");
    }

    public IActionResult Checkout()
    {
        return RedirectToAction("Checkout", "Order");
    }
}
