using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using BuyukanneOrguleri.Web.Models;

namespace BuyukanneOrguleri.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminOrdersController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AdminOrdersController(
            IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        private HttpClient CreateApiClient()
        {
            var client = _httpClientFactory.CreateClient("Api");

            var token = HttpContext.Session.GetString("AccessToken");

            if (!string.IsNullOrEmpty(token))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }

            return client;
        }

        private async Task<IActionResult> LoginAgain()
        {
            HttpContext.Session.Remove("AccessToken");

            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Login", "Account");
        }

        // Bütün siparilleri listeleme
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                var client = CreateApiClient();

                var response = await client.GetAsync(
                    "api/Orders/admin");

                if (response.StatusCode == HttpStatusCode.Unauthorized)
                    return await LoginAgain();

                if (response.StatusCode == HttpStatusCode.Forbidden)
                    return RedirectToAction("AccessDenied", "Account");

                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Error = "Siparişler yüklenemedi.";

                    return View(new List<OrderViewModel>());
                }

                var orders = await response.Content
                    .ReadFromJsonAsync<List<OrderViewModel>>();

                return View(orders ?? new List<OrderViewModel>());
            }
            catch (HttpRequestException)
            {
                ViewBag.Error = "API bağlantısı kurulamadı.";

                return View(new List<OrderViewModel>());
            }
        }

        // Sipariş durumunu güncelleme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(
            [FromRoute] int id,
            AdminOrderStatusViewModel model)
        {
            if (id <= 0 || id != model.Id)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Geçersiz sipariş durumu.";

                return RedirectToAction(nameof(Index));
            }

            try
            {
                var client = CreateApiClient();

                var response = await client.PutAsJsonAsync(
                    $"api/Orders/admin/{id}/status",
                    new
                    {
                        model.Status
                    });

                if (response.StatusCode == HttpStatusCode.Unauthorized)
                    return await LoginAgain();

                if (response.StatusCode == HttpStatusCode.Forbidden)
                    return RedirectToAction("AccessDenied", "Account");

                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    TempData["Error"] = "Sipariş bulunamadı.";

                    return RedirectToAction(nameof(Index));
                }

                if (!response.IsSuccessStatusCode)
                {
                    TempData["Error"] =
                        "Sipariş durumu güncellenemedi.";

                    return RedirectToAction(nameof(Index));
                }

                TempData["Success"] =
                    "Sipariş durumu başarıyla güncellendi.";
            }
            catch (HttpRequestException)
            {
                TempData["Error"] =
                    "Bağlantı hatası oluştu. Sipariş durumunu kontrol ediniz.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}