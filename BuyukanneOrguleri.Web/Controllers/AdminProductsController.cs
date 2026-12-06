using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Net;
using System.Net.Http.Headers;
using BuyukanneOrguleri.Web.Models;

namespace BuyukanneOrguleri.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminProductsController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AdminProductsController(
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

        private async Task LoadCategories(int selectedId = 0)
        {
            var categories = new List<AdminCategoryViewModel>();

            try
            {
                var client = CreateApiClient();

                categories = await client.GetFromJsonAsync
                    <List<AdminCategoryViewModel>>("api/Categories")
                    ?? new List<AdminCategoryViewModel>();
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError(
                    "", "Kategoriler yüklenemedi.");
            }

            ViewBag.Categories = new SelectList(
                categories, "Id", "Name", selectedId);
        }

        // Ürünleri listeleme
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var client = CreateApiClient();

            var response = await client.GetAsync(
                "api/Products/admin");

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
                ViewBag.Error = "Ürünler yüklenirken bir hata oluştu.";

                return View(new List<AdminProductViewModel>());
            }

            var products = await response.Content
                .ReadFromJsonAsync<List<AdminProductViewModel>>();

            return View(
                products ?? new List<AdminProductViewModel>());
        }

        // Yeni ürün ekleme sayfası
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadCategories();

            return View(new AdminProductFormViewModel
            {
                IsActive = true
            });
        }

        // Yeni ürünü kaydetme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            AdminProductFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await LoadCategories(model.CategoryId);

                return View(model);
            }

            var client = CreateApiClient();

            try
            {
                var response = await client.PostAsJsonAsync(
                    "api/Products/admin", new
                    {
                        model.Name,
                        model.Description,
                        model.Price,
                        model.Stock,
                        model.ImageUrl,
                        model.CategoryId,
                        model.IsActive
                    });

                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    return await LoginAgain();
                }

                if (response.StatusCode == HttpStatusCode.Forbidden)
                {
                    return RedirectToAction(
                        "AccessDenied", "Account");
                }

                if (!response.IsSuccessStatusCode)
                {
                    ModelState.AddModelError(
                        "", "Ürün kaydedilemedi. Bilgileri kontrol ediniz.");

                    await LoadCategories(model.CategoryId);

                    return View(model);
                }

                TempData["Success"] =
                    "Ürün başarıyla oluşturuldu.";

                return RedirectToAction(nameof(Index));
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError(
                    "", "API bağlantısı kesildi. Tekrar kaydetmeden önce ürün listesini kontrol ediniz.");

                await LoadCategories(model.CategoryId);

                return View(model);
            }
        }

        // Ürün düzenleme sayfası
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var client = CreateApiClient();

            try
            {
                var response = await client.GetAsync(
                    $"api/Products/admin/{id}");

                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    return await LoginAgain();
                }

                if (response.StatusCode == HttpStatusCode.Forbidden)
                {
                    return RedirectToAction(
                        "AccessDenied", "Account");
                }

                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    return NotFound("Ürün bulunamadı.");
                }

                if (!response.IsSuccessStatusCode)
                {
                    return StatusCode(502,
                        "Ürün bilgileri yüklenemedi.");
                }

                var product = await response.Content
                    .ReadFromJsonAsync<AdminProductViewModel>();

                if (product == null)
                {
                    return NotFound();
                }

                var model = new AdminProductFormViewModel
                {
                    Id = product.Id,
                    Name = product.Name,
                    Description = product.Description,
                    Price = product.Price,
                    Stock = product.Stock,
                    ImageUrl = product.ImageUrl,
                    CategoryId = product.CategoryId,
                    IsActive = product.IsActive
                };

                await LoadCategories(model.CategoryId);

                return View(model);
            }
            catch (HttpRequestException)
            {
                return StatusCode(503,
                    "API bağlantısı kurulamadı.");
            }
        }

        // Ürün bilgilerini güncelleme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            [FromRoute] int id, AdminProductFormViewModel model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                await LoadCategories(model.CategoryId);

                return View(model);
            }

            var client = CreateApiClient();

            try
            {
                var response = await client.PutAsJsonAsync(
                    $"api/Products/admin/{id}", new
                    {
                        model.Name,
                        model.Description,
                        model.Price,
                        model.Stock,
                        model.ImageUrl,
                        model.CategoryId,
                        model.IsActive
                    });

                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    return await LoginAgain();
                }

                if (response.StatusCode == HttpStatusCode.Forbidden)
                {
                    return RedirectToAction(
                        "AccessDenied", "Account");
                }

                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    return NotFound("Ürün bulunamadı.");
                }

                if (!response.IsSuccessStatusCode)
                {
                    ModelState.AddModelError(
                        "", "Ürün güncellenemedi. Bilgileri kontrol ediniz.");

                    await LoadCategories(model.CategoryId);

                    return View(model);
                }

                TempData["Success"] =
                    "Ürün başarıyla güncellendi.";

                return RedirectToAction(nameof(Index));
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError(
                    "", "API bağlantısı kesildi. Tekrar kaydetmeden önce ürün bilgilerini kontrol ediniz.");

                await LoadCategories(model.CategoryId);

                return View(model);
            }
        }

        // Ürünü satıştan kaldırma
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }

            var client = CreateApiClient();

            try
            {
                var response = await client.DeleteAsync(
                    $"api/Products/admin/{id}");

                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    return await LoginAgain();
                }

                if (response.StatusCode == HttpStatusCode.Forbidden)
                {
                    return RedirectToAction(
                        "AccessDenied", "Account");
                }

                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    TempData["Error"] = "Ürün bulunamadı.";

                    return RedirectToAction(nameof(Index));
                }

                if (!response.IsSuccessStatusCode)
                {
                    TempData["Error"] =
                        "Ürün satıştan kaldırılamadı.";

                    return RedirectToAction(nameof(Index));
                }

                TempData["Success"] =
                    "Ürün başarıyla satıştan kaldırıldı.";

                return RedirectToAction(nameof(Index));
            }
            catch (HttpRequestException)
            {
                TempData["Error"] =
                    "API bağlantısı kesildi. Ürünün satış durumunu kontrol ediniz.";

                return RedirectToAction(nameof(Index));
            }
        }
    }
}