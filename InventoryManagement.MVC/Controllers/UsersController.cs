using InventoryManagement.MVC.Models;
using InventoryManagement.WebApi.Models.Users;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace InventoryManagement.MVC.Controllers;

[Route("Users")]
public class UsersController : Controller
{
    private readonly HttpClient _httpClient;

    public UsersController()
    {
        _httpClient = new HttpClient();
        _httpClient.BaseAddress = new Uri("https://inventorymanagementwebapi20250904013224-dmbvbreme4e8fycd.canadacentral-01.azurewebsites.net/api/"); // Your Web API base
    }
    [HttpGet]
    public IActionResult Index() => View();

    [HttpGet("Create")]
    public IActionResult Create()
    {
        return View();
    }

    // 👉 CREATE USER (POST)
    [HttpPost("Create")]
    public IActionResult Create(UserCreateModel user)
    {
        if (ModelState.IsValid)
        {
            string jsonData = JsonSerializer.Serialize(user);
            StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");

            HttpResponseMessage response = _httpClient.PostAsync("users", content).Result;

            if (response.IsSuccessStatusCode)
            {
                TempData["ApiStatus"] = "✅ User created successfully!";
                return RedirectToAction("GetUsers");
            }
            else
            {
                // Handle specific status codes with user-friendly messages
                switch (response.StatusCode)
                {
                    case HttpStatusCode.Conflict: // 409
                        ViewBag.ApiStatus = "⚠️ A user with this phone number already exists. Please use a different phone number.";
                        break;

                    case HttpStatusCode.BadRequest: // 400
                                                    // Try to parse validation errors from API response
                        string errorResponse = response.Content.ReadAsStringAsync().Result;
                        try
                        {
                            var apiResponse = JsonSerializer.Deserialize<Response<object>>(errorResponse,
                                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                            if (apiResponse?.Message != null)
                            {
                                ViewBag.ApiStatus = $"⚠️ {apiResponse.Message}";
                            }
                            else
                            {
                                ViewBag.ApiStatus = "⚠️ Please check your input and try again.";
                            }
                        }
                        catch
                        {
                            ViewBag.ApiStatus = "⚠️ Please check your input and try again.";
                        }
                        break;

                    default:
                        ViewBag.ApiStatus = "❌ Failed to create user. Please try again.";
                        break;
                }
            }
        }
        return View(user);
    }

    // 👉 GET ALL USERS
    [HttpGet("GetUsers")]
    public IActionResult GetUsers(int? pageIndex = 1, int? pageSize = 10, string orderBy = "Id", string orderType = "asc", string? search = null)
    {
        List<UserViewModel> users = new();

        var token = HttpContext.Session.GetString("AuthToken");
        if (string.IsNullOrEmpty(token))
        {
            ViewBag.ApiStatus = "⚠️ You must be logged in first!";
            return RedirectToAction("Login", "Auth"); // Redirect to Home/Login
        }

        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        string url = $"users?PageIndex={pageIndex}&PageSize={pageSize}&OrderBy={orderBy}&OrderType={orderType}";

        HttpResponseMessage response = _httpClient.GetAsync(url).Result;

        if (response.IsSuccessStatusCode)
        {
            string data = response.Content.ReadAsStringAsync().Result;
            var apiResponse = JsonSerializer.Deserialize<Response<List<UserViewModel>>>(data,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            users = apiResponse?.Data ?? new List<UserViewModel>();
            ViewBag.ApiStatus = $"✅ Loaded {users.Count} users.";
        }
        else
        {
            ViewBag.ApiStatus = $"❌ Load Failed: {(int)response.StatusCode} - {response.ReasonPhrase}";
        }

        // Preserve filter parameters
        ViewData["PageIndex"] = pageIndex ?? 1;
        ViewData["PageSize"] = pageSize ?? 10;
        ViewData["OrderBy"] = orderBy;
        ViewData["OrderType"] = orderType;
        ViewData["Search"] = search;

        return View(users);
    }

    [HttpPost("Update/{id}")]
    public async Task<IActionResult> Update(long id, UserUpdateModel model)
    {
        var token = HttpContext.Session.GetString("AuthToken");
        if (string.IsNullOrEmpty(token))
            return RedirectToAction("Login", "Auth");

        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        var json = JsonSerializer.Serialize(model);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _httpClient.PutAsync($"users/{id}", content);

        if (response.IsSuccessStatusCode)
        {
            TempData["SuccessMessage"] = "✅ User updated successfully!";
        }
        else
        {
            TempData["ErrorMessage"] = $"❌ Update failed: {response.StatusCode}";
        }

        return RedirectToAction("GetUsers", "Users");
    }

    [HttpGet("Edit/{id}")] 
    public async Task<IActionResult> Edit(long id) 
    { var token = HttpContext.Session.GetString("AuthToken"); 
        if (string.IsNullOrEmpty(token)) return RedirectToAction("Login"); 
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token); 
        var response = await _httpClient.GetAsync($"users/{id}"); 
        if (response.IsSuccessStatusCode) 
        { 
            var data = await response.Content.ReadAsStringAsync(); 
            var apiResponse = JsonSerializer.Deserialize<Response<UserViewModel>>(data, new JsonSerializerOptions 
            { 
                PropertyNameCaseInsensitive = true 
            }); 
            if (apiResponse?.Data != null) return View(apiResponse.Data); 
        } 
        TempData["ErrorMessage"] = $"Failed to load user: {(int)response.StatusCode}"; 
        return RedirectToAction("GetUsers"); 
    }
}
