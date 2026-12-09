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
    public class AdminCategoriesController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AdminCategoriesController(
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

        // Kategori listeleme
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                var client = CreateApiClient();

                var response = await client.GetAsync(
                    "api/Categories/admin");

                if (response.StatusCode == HttpStatusCode.Unauthorized)
                    return await LoginAgain();

                if (response.StatusCode == HttpStatusCode.Forbidden)
                    return RedirectToAction("AccessDenied", "Account");

                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Error = "Kategoriler yüklenemedi.";
                    return View(new List<AdminCategoryViewModel>());
                }

                var categories = await response.Content
                    .ReadFromJsonAsync<List<AdminCategoryViewModel>>();

                return View(categories ?? new List<AdminCategoryViewModel>());
            }
            catch (HttpRequestException)
            {
                ViewBag.Error = "API bağlantısı kurulamadı.";
                return View(new List<AdminCategoryViewModel>());
            }
        }

        // Yeni kategori ekleme ekranı
        [HttpGet]
        public IActionResult Create()
        {
            return View(new AdminCategoryFormViewModel());
        }

        // Yeni kategori kaydetme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            AdminCategoryFormViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var client = CreateApiClient();

                var response = await client.PostAsJsonAsync(
                    "api/Categories/admin",
                    new
                    {
                        model.Name,
                        model.Description,
                        model.IsActive
                    });

                if (response.StatusCode == HttpStatusCode.Unauthorized)
                    return await LoginAgain();

                if (response.StatusCode == HttpStatusCode.Forbidden)
                    return RedirectToAction("AccessDenied", "Account");

                if (!response.IsSuccessStatusCode)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "Kategori eklenemedi. Kategori adını kontrol ediniz.");

                    return View(model);
                }

                TempData["Success"] = "Kategori başarıyla oluşturuldu.";

                return RedirectToAction(nameof(Index));
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Bağlantı hatası oluştu. Tekrar denemeden önce kategori listesini kontrol ediniz.");

                return View(model);
            }
        }

        // Kategori düzenleme ekranı
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var client = CreateApiClient();

                var response = await client.GetAsync(
                    $"api/Categories/admin/{id}");

                if (response.StatusCode == HttpStatusCode.Unauthorized)
                    return await LoginAgain();

                if (response.StatusCode == HttpStatusCode.Forbidden)
                    return RedirectToAction("AccessDenied", "Account");

                if (response.StatusCode == HttpStatusCode.NotFound)
                    return NotFound();

                if (!response.IsSuccessStatusCode)
                    return StatusCode(502);

                var category = await response.Content
                    .ReadFromJsonAsync<AdminCategoryViewModel>();

                if (category == null)
                    return NotFound();

                var model = new AdminCategoryFormViewModel
                {
                    Id = category.Id,
                    Name = category.Name,
                    Description = category.Description,
                    IsActive = category.IsActive
                };

                return View(model);
            }
            catch (HttpRequestException)
            {
                return StatusCode(503);
            }
        }

        // Kategori güncelleme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            [FromRoute] int id,
            AdminCategoryFormViewModel model)
        {
            if (id != model.Id)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var client = CreateApiClient();

                var response = await client.PutAsJsonAsync(
                    $"api/Categories/admin/{id}",
                    new
                    {
                        model.Name,
                        model.Description,
                        model.IsActive
                    });

                if (response.StatusCode == HttpStatusCode.Unauthorized)
                    return await LoginAgain();

                if (response.StatusCode == HttpStatusCode.Forbidden)
                    return RedirectToAction("AccessDenied", "Account");

                if (response.StatusCode == HttpStatusCode.NotFound)
                    return NotFound();

                if (!response.IsSuccessStatusCode)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "Kategori güncellenemedi. Kategori adını kontrol ediniz.");

                    return View(model);
                }

                TempData["Success"] = "Kategori başarıyla güncellendi.";

                return RedirectToAction(nameof(Index));
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Bağlantı hatası oluştu. Kategori listesini kontrol ediniz.");

                return View(model);
            }
        }

        // Kategoriyi pasife işlemş için
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            if (id <= 0)
                return BadRequest();

            try
            {
                var client = CreateApiClient();

                var response = await client.DeleteAsync(
                    $"api/Categories/admin/{id}");

                if (response.StatusCode == HttpStatusCode.Unauthorized)
                    return await LoginAgain();

                if (response.StatusCode == HttpStatusCode.Forbidden)
                    return RedirectToAction("AccessDenied", "Account");

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] =
                        "Kategori başarıyla pasife alındı.";
                }
                else
                {
                    TempData["Error"] =
                        "Kategori pasife alınamadı.";
                }
            }
            catch (HttpRequestException)
            {
                TempData["Error"] =
                    "Bağlantı hatası oluştu. Kategori durumunu kontrol ediniz.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}