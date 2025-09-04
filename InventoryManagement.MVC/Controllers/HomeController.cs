using InventoryManagement.MVC.Customs;
using InventoryManagement.MVC.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

[SessionAuthorize]
public class HomeController : Controller
{
    Uri baseAddress = new Uri("https://inventorymanagementwebapi20250904013224-dmbvbreme4e8fycd.canadacentral-01.azurewebsites.net/api/");
    private readonly ILogger<HomeController> _logger;
    private readonly HttpClient _httpClient;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
        _httpClient = new HttpClient { BaseAddress = baseAddress };
    }

    [HttpGet]
    public IActionResult Index() => View();

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}