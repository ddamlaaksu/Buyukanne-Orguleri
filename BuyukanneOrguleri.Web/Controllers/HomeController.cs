using System.Diagnostics;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using BuyukanneOrguleri.Web.Models;

namespace BuyukanneOrguleri.Web.Controllers;

public class HomeController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public HomeController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    // Ana sayfa
    public async Task<IActionResult> Index()
    {
        var client = _httpClientFactory.CreateClient("Api");

        var products = await client.GetFromJsonAsync<List<ProductViewModel>>(
            "api/Products"
        );

        return View(products ?? new List<ProductViewModel>());
    }

    // Ürün detay sayfası
    public async Task<IActionResult> Details(int id)
    {
        var client = _httpClientFactory.CreateClient("Api");

        var response = await client.GetAsync($"api/Products/{id}");

        if (!response.IsSuccessStatusCode)
        {
            return NotFound();
        }

        var product = await response.Content
            .ReadFromJsonAsync<ProductViewModel>();

        if (product == null)
        {
            return NotFound();
        }

        return View(product);
    }

    // Hakkımızda sayfası
    public IActionResult About()
    {
        return View();
    }

    // Gizlilik politikası
    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}