using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using BuyukanneOrguleri.Web.Models;
using System.Text.Json;
using System.Net;
using System.Net.Http.Json;
using System.Net.Http.Headers;

namespace BuyukanneOrguleri.Web.Controllers;

[Authorize(Roles = "Customer")]
public class OrdersController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public OrdersController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    // Sepetteki ürünleri getir
    private List<CartItemViewModel> GetCart()
    {
        var cart = HttpContext.Session.GetString("Cart");

        return cart == null
            ? new List<CartItemViewModel>()
            : JsonSerializer.Deserialize<List<CartItemViewModel>>(cart)
              ?? new List<CartItemViewModel>();
    }

    // API bağlantısı ve erişim tokenı
    private HttpClient CreateApiClient()
    {
        var client = _httpClientFactory.CreateClient("Api");

        var token = HttpContext.Session.GetString("AccessToken");

        if (!string.IsNullOrWhiteSpace(token))
        {
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        return client;
    }

    // Oturum süresi dolduğunda
    private async Task<IActionResult> LoginAgain()
    {
        HttpContext.Session.Remove("AccessToken");

        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);

        return RedirectToAction("Login", "Account");
    }

    // Sipariş verme ekranı
    [HttpGet]
    public IActionResult Checkout()
    {
        var cart = GetCart();

        if (!cart.Any())
        {
            return RedirectToAction("Index", "Cart");
        }

        var model = new CheckoutViewModel
        {
            CartItems = cart
        };

        return View(model);
    }

    // Siparişi oluştur
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(
        CheckoutViewModel model)
    {
        model.CartItems = GetCart();

        if (!model.CartItems.Any())
        {
            return RedirectToAction("Index", "Cart");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var client = CreateApiClient();

        var request = new
        {
            model.FullName,
            model.PhoneNumber,
            model.ShippingAddress,

            Items = model.CartItems.Select(x => new
            {
                x.ProductId,
                x.Quantity
            }).ToList()
        };

        var response = await client.PostAsJsonAsync(
            "api/Orders", request);

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            return await LoginAgain();
        }

        if (response.StatusCode == HttpStatusCode.Forbidden)
        {
            return RedirectToAction("AccessDenied", "Account");
        }

        if (!response.IsSuccessStatusCode)
        {
            var message = "Sipariş oluşturulamadı. Lütfen tekrar deneyiniz.";

            if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                try
                {
                    var error = await response.Content
                        .ReadFromJsonAsync<ApiErrorResponse>();

                    if (!string.IsNullOrWhiteSpace(error?.Message))
                    {
                        message = error.Message;
                    }
                }
                catch (JsonException)
                {
                    // Varsayılan hata mesajı kullanılır.
                }
            }

            ModelState.AddModelError(string.Empty, message);

            return View(model);
        }

        // Başarılı siparişten sonra sepeti temizle
        HttpContext.Session.Remove("Cart");

        TempData["Success"] = "Siparişiniz başarıyla oluşturuldu!";

        return RedirectToAction(nameof(MyOrders));
    }

    // Müşterinin siparişlerini listele
    [HttpGet]
    public async Task<IActionResult> MyOrders()
    {
        var client = CreateApiClient();

        var response = await client.GetAsync("api/Orders/my");

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            return await LoginAgain();
        }

        if (response.StatusCode == HttpStatusCode.Forbidden)
        {
            return RedirectToAction("AccessDenied", "Account");
        }

        if (!response.IsSuccessStatusCode)
        {
            ViewBag.Error = "Siparişleriniz yüklenemedi.";

            return View(new List<OrderViewModel>());
        }

        var orders = await response.Content
            .ReadFromJsonAsync<List<OrderViewModel>>();

        return View(orders ?? new List<OrderViewModel>());
    }

    private class ApiErrorResponse
    {
        public string? Message { get; set; }
    }
}