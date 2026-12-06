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
    public class AdminController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AdminController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var model = new AdminDashboardViewModel();

            var client = _httpClientFactory.CreateClient("Api");

            var token = HttpContext.Session.GetString("AccessToken");

            if (string.IsNullOrEmpty(token))
            {
                return await LoginAgain();
            }

            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            try
            {
                var productsTask = client.GetAsync(
                    "api/Products/admin");

                var categoriesTask = client.GetAsync(
                    "api/Categories/admin");

                var ordersTask = client.GetAsync(
                    "api/Orders/admin");

                await Task.WhenAll(
                    productsTask,
                    categoriesTask,
                    ordersTask);

                var productsResponse = await productsTask;
                var categoriesResponse = await categoriesTask;
                var ordersResponse = await ordersTask;

                var responses = new[]
                {
                    productsResponse,
                    categoriesResponse,
                    ordersResponse
                };

                if (responses.Any(r =>
                    r.StatusCode == HttpStatusCode.Unauthorized))
                {
                    return await LoginAgain();
                }

                if (responses.Any(r =>
                    r.StatusCode == HttpStatusCode.Forbidden))
                {
                    return RedirectToAction(
                        "AccessDenied", "Account");
                }

                if (responses.Any(r => !r.IsSuccessStatusCode))
                {
                    ViewBag.Error =
                        "Yönetici paneli istatistikleri yüklenemedi.";

                    return View(model);
                }

                var products = await productsResponse.Content
                    .ReadFromJsonAsync<List<AdminProductViewModel>>();

                var categories = await categoriesResponse.Content
                    .ReadFromJsonAsync<List<AdminCategoryViewModel>>();

                var orders = await ordersResponse.Content
                    .ReadFromJsonAsync<List<OrderViewModel>>();

                model.TotalProducts = products?.Count ?? 0;

                model.TotalCategories = categories?.Count ?? 0;

                model.TotalOrders = orders?.Count ?? 0;

                model.TotalOrderAmount =
                    orders?.Sum(o => o.TotalAmount) ?? 0;

                return View(model);
            }
            catch (HttpRequestException)
            {
                ViewBag.Error =
                    "API bağlantısı kurulamadı. İstatistikler yüklenemedi.";

                return View(model);
            }
        }

        private async Task<IActionResult> LoginAgain()
        {
            HttpContext.Session.Remove("AccessToken");

            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Login", "Account");
        }
    }
}