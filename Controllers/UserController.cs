using EcommerceApp.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;

namespace EcommerceApp.Controllers
{
    public class UserController : Controller
    {
        private readonly HttpClient _httpClient;

        public UserController()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("https://localhost:7127/");  // API Base URL
        }

        // Registration Form
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Handle Registration
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] RegisterModel model)
        {
            var json = JsonConvert.SerializeObject(model);
            var data = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("api/User/Register", data);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "User registered successfully!";
                 return RedirectToAction("Login");
            }

            ModelState.AddModelError("", "Failed to register user.");

           
            return View(model);
        }

        // Login Form
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // Handle Login
        [HttpPost]
        public async Task<IActionResult> Login([FromForm] LoginModel model)
        
        {
            var json = JsonConvert.SerializeObject(model);
            var data = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("api/User/Login", data);

            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                dynamic result = JsonConvert.DeserializeObject<dynamic>(responseContent);

                // ✅ Fetch and store UserID and Role in Session
                string userId = result.userID;
                string role = result.role;

                HttpContext.Session.SetString("UserID", userId);
                HttpContext.Session.SetString("UserRole", role);

                TempData["Success"] = "Login successful!";

                // ✅ Redirect based on Role
                if (role == "Admin")
                    return RedirectToAction("Index", "Product");  // Or Admin Dashboard
                else
                    return RedirectToAction("Index", "Product");  // Or User Dashboard
            }

            ModelState.AddModelError("", "Invalid username or password.");
            return View(model);
        }
    }
}
