using InventoryManagement.MVC.Models;
using InventoryManagement.WebApi.Models.Accounts;
using InventoryManagement.WebApi.Models.Users;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Text;
using System.Text.Json;

namespace InventoryManagement.MVC.Controllers;

[Route("Auth")]
public class AuthController : Controller
{
    private readonly HttpClient _httpClient;
    private readonly Uri baseAddress = new Uri("https://inventorymanagementwebapi20250904013224-dmbvbreme4e8fycd.canadacentral-01.azurewebsites.net/api/");

    public AuthController()
    {
        _httpClient = new HttpClient { BaseAddress = baseAddress };
    }

    // 👉 CREATE USER (GET)
    [HttpGet("Register")]
    public IActionResult Register()
    {
        return View();
    }

    // 👉 CREATE USER (POST)
    [HttpPost("Register")]
    public IActionResult Register(UserCreateModel user)
    {
        if (ModelState.IsValid)
        {
            string jsonData = JsonSerializer.Serialize(user);
            StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");

            HttpResponseMessage response = _httpClient.PostAsync("users", content).Result;

            if (response.IsSuccessStatusCode)
            {
                TempData["ApiStatus"] = "✅ User created successfully!";
                return RedirectToAction("Login");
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

    // -------------------- LOGIN --------------------
    [HttpGet("Login")]
    public IActionResult Login() => View();

    [HttpPost("Login")]
    public IActionResult Login(LoginModel loginModel)
    {
        if (ModelState.IsValid)
        {
            string phone = Uri.EscapeDataString(loginModel.Phone);
            string password = Uri.EscapeDataString(loginModel.Password);
            string url = $"accounts/login?Phone={phone}&Password={password}";

            HttpResponseMessage response = _httpClient.GetAsync(url).Result;

            if (response.IsSuccessStatusCode)
            {
                string responseData = response.Content.ReadAsStringAsync().Result;
                var apiResponse = JsonSerializer.Deserialize<Response<UserLoginViewModel>>(responseData,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                var user = apiResponse?.Data;
                if (user != null)
                {
                    // Store in session (you're already doing this)
                    HttpContext.Session.SetString("AuthToken", user.Token ?? "");
                    HttpContext.Session.SetString("UserName", user.FirstName ?? "");

                    // Set TempData for welcome message
                    TempData["ApiStatus"] = $"Welcome, {user.FirstName}!";

                    // Redirect to home page
                    return RedirectToAction("Index", "Home");
                }
            }
            else
            {
                string error = response.Content.ReadAsStringAsync().Result;
                ViewBag.ApiStatus = $"Login Failed: {(int)response.StatusCode} - {response.StatusCode}\nMessage: {error}";
            }
        }
        return View(loginModel);
    }

    // -------------------- SEND CODE --------------------
    [HttpGet("SendCode")]
    public IActionResult SendCode() => View();

    [HttpPost("SendCode")]
    public IActionResult SendCode(SendCodeModel model)
    {
        if (ModelState.IsValid)
        {
            try
            {
                // Encode the phone number for URL
                string encodedPhone = Uri.EscapeDataString(model.Phone);
                string url = $"accounts/send-code?Phone={encodedPhone}";

                // Send GET request instead of POST since API expects query parameter
                HttpResponseMessage response = _httpClient.GetAsync(url).Result;

                if (response.IsSuccessStatusCode)
                {
                    TempData["ApiStatus"] = "Verification code sent successfully!";
                    TempData["Phone"] = model.Phone; // carry phone to next step
                    return RedirectToAction("ConfirmCode");
                }
                else
                {
                    string error = response.Content.ReadAsStringAsync().Result;
                    ViewBag.ApiStatus = $"Send Code Failed: {(int)response.StatusCode} - {response.StatusCode}\nMessage: {error}";
                }
            }
            catch (Exception ex)
            {
                ViewBag.ApiStatus = $"Send Code Failed: {ex.Message}";
            }
        }
        return View(model);
    }

    // -------------------- CONFIRM CODE --------------------
    [HttpGet("ConfirmCode")]
    public IActionResult ConfirmCode()
    {
        var model = new ConfirmCodeModel { Phone = TempData["Phone"] as string };
        TempData.Keep("Phone"); // keep phone for ResetPassword step
        return View(model);
    }

    [HttpPost("ConfirmCode")]
    public IActionResult ConfirmCode(ConfirmCodeModel model)
    {
        if (ModelState.IsValid)
        {
            try
            {
                // Encode parameters for URL
                string encodedPhone = Uri.EscapeDataString(model.Phone);
                string encodedCode = Uri.EscapeDataString(model.Code);
                string url = $"accounts/confirm-code?Phone={encodedPhone}&Code={encodedCode}";

                // Send GET request since API expects query parameters
                HttpResponseMessage response = _httpClient.GetAsync(url).Result;

                if (response.IsSuccessStatusCode)
                {
                    // Read and parse the response content
                    string jsonResponse = response.Content.ReadAsStringAsync().Result;
                    var apiResponse = JsonSerializer.Deserialize<Response<bool>>(jsonResponse,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    // Check if the code confirmation was successful
                    if (apiResponse?.Data == true)
                    {
                        TempData["ApiStatus"] = "Code confirmed successfully!";
                        TempData["Phone"] = model.Phone; // carry forward
                        return RedirectToAction("ResetPassword");
                    }
                    else
                    {
                        // Code was incorrect
                        ViewBag.ApiStatus = "Invalid verification code. Please try again.";
                    }
                }
                else
                {
                    string error = response.Content.ReadAsStringAsync().Result;
                    ViewBag.ApiStatus = $"Confirm Code Failed: {(int)response.StatusCode} - {response.StatusCode}\nMessage: {error}";
                }
            }
            catch (Exception ex)
            {
                ViewBag.ApiStatus = $"Confirm Code Failed: {ex.Message}";
            }
        }
        return View(model);
    }

    // -------------------- RESET PASSWORD --------------------
    [HttpGet("ResetPassword")]
    public IActionResult ResetPassword()
    {
        var model = new ResetPasswordModel { Phone = TempData["Phone"] as string };
        return View(model);
    }

    [HttpPost("ResetPassword")]
    public IActionResult ResetPassword(ResetPasswordModel model)
    {
        if (ModelState.IsValid)
        {
            try
            {
                // Encode parameters for URL
                string encodedPhone = Uri.EscapeDataString(model.Phone);
                string encodedPassword = Uri.EscapeDataString(model.NewPassword);
                string url = $"accounts/reset-password?Phone={encodedPhone}&NewPassword={encodedPassword}";

                // Create PATCH request
                HttpRequestMessage request = new HttpRequestMessage(new HttpMethod("PATCH"), url);

                HttpResponseMessage response = _httpClient.SendAsync(request).Result;

                if (response.IsSuccessStatusCode)
                {
                    TempData["ApiStatus"] = "Password reset successfully! Please login.";
                    return RedirectToAction("Login");
                }
                else
                {
                    string error = response.Content.ReadAsStringAsync().Result;
                    ViewBag.ApiStatus = $"Reset Password Failed: {(int)response.StatusCode} - {response.StatusCode}\nMessage: {error}";
                }
            }
            catch (Exception ex)
            {
                ViewBag.ApiStatus = $"Reset Password Failed: {ex.Message}";
            }
        }
        return View(model);
    }
    [HttpPost("Logout")]
    public IActionResult Logout()
    {
        // Clear all session data
        HttpContext.Session.Clear();

        // Optionally set a success message
        TempData["ApiStatus"] = "You have been successfully logged out.";

        // Redirect to login page or home page
        return RedirectToAction("Login", "Auth");
    }
}