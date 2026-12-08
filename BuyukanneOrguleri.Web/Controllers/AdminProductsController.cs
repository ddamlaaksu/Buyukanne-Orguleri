
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.Net;
using System.Net.Http.Headers;
using BuyukanneOrguleri.Web.Models;

namespace BuyukanneOrguleri.Web.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminProductsController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IWebHostEnvironment _environment;

        public AdminProductsController(
            IHttpClientFactory httpClientFactory,
            IWebHostEnvironment environment)
        {
            _httpClientFactory = httpClientFactory;
            _environment = environment;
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

        // Fotoğraf yükleme
        private async Task<string?> SaveImageAsync(IFormFile? file)
        {
            if (file == null)
            {
                return null;
            }

            const long maxFileSize = 5 * 1024 * 1024;

            if (file.Length == 0 || file.Length > maxFileSize)
            {
                ModelState.AddModelError(
                    "ImageFile",
                    "Fotoğraf boş olmamalı ve 5 MB'ı geçmemelidir.");

                return null;
            }

            var extension = Path.GetExtension(file.FileName)
                .ToLowerInvariant();

            var allowedExtensions = new[]
            {
                ".jpg", ".jpeg", ".png", ".webp"
            };

            if (!allowedExtensions.Contains(extension))
            {
                ModelState.AddModelError(
                    "ImageFile",
                    "Sadece JPG, JPEG, PNG ve WebP yükleyebilirsiniz.");

                return null;
            }

            string? filePath = null;

            try
            {
                using var input = file.OpenReadStream();

                var header = new byte[12];

                if (input.Length < header.Length)
                {
                    ModelState.AddModelError(
                        "ImageFile", "Geçersiz fotoğraf dosyası.");

                    return null;
                }

                await input.ReadExactlyAsync(header);

                bool validSignature = extension switch
                {
                    ".jpg" or ".jpeg" =>
                        header[0] == 0xFF &&
                        header[1] == 0xD8 &&
                        header[2] == 0xFF,

                    ".png" =>
                        header.Take(8).SequenceEqual(
                            new byte[]
                            {
                                0x89, 0x50, 0x4E, 0x47,
                                0x0D, 0x0A, 0x1A, 0x0A
                            }),

                    ".webp" =>
                        header[0] == 0x52 &&
                        header[1] == 0x49 &&
                        header[2] == 0x46 &&
                        header[3] == 0x46 &&
                        header[8] == 0x57 &&
                        header[9] == 0x45 &&
                        header[10] == 0x42 &&
                        header[11] == 0x50,

                    _ => false
                };

                if (!validSignature)
                {
                    ModelState.AddModelError(
                        "ImageFile",
                        "Dosya içeriği fotoğraf formatıyla uyuşmuyor.");

                    return null;
                }

                var uploadFolder = Path.Combine(
                    _environment.WebRootPath,
                    "uploads",
                    "products");

                Directory.CreateDirectory(uploadFolder);

                var fileName =
                    Guid.NewGuid().ToString("N") + extension;

                filePath = Path.Combine(uploadFolder, fileName);

                input.Position = 0;

                using (var output = new FileStream(
                    filePath, FileMode.CreateNew))
                {
                    await input.CopyToAsync(output);
                }

                return "/uploads/products/" + fileName;
            }
            catch (Exception ex) when (
                ex is IOException ||
                ex is UnauthorizedAccessException)
            {
                if (filePath != null)
                {
                    try
                    {
                        System.IO.File.Delete(filePath);
                    }
                    catch (IOException) { }
                    catch (UnauthorizedAccessException) { }
                }

                ModelState.AddModelError(
                    "ImageFile",
                    "Fotoğraf kaydedilemedi. Tekrar deneyiniz.");

                return null;
            }
        }

        // Başarısız yüklemeleri temizleme
        private void DeleteUploadedImage(string? imageUrl)
        {
            const string prefix = "/uploads/products/";

            if (string.IsNullOrEmpty(imageUrl) ||
                !imageUrl.StartsWith(prefix, StringComparison.Ordinal))
            {
                return;
            }

            var fileName = imageUrl.Substring(prefix.Length);

            if (fileName != Path.GetFileName(fileName) ||
                !Guid.TryParseExact(
                    Path.GetFileNameWithoutExtension(fileName),
                    "N", out _))
            {
                return;
            }

            var filePath = Path.Combine(
                _environment.WebRootPath,
                "uploads",
                "products",
                fileName);

            try
            {
                System.IO.File.Delete(filePath);
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        // Ürünleri listeleme
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var client = CreateApiClient();

            try
            {
                var response = await client.GetAsync(
                    "api/Products/admin");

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
                    ViewBag.Error =
                        "Ürünler yüklenirken bir hata oluştu.";

                    return View(new List<AdminProductViewModel>());
                }

                var products = await response.Content
                    .ReadFromJsonAsync<List<AdminProductViewModel>>();

                return View(
                    products ?? new List<AdminProductViewModel>());
            }
            catch (HttpRequestException)
            {
                ViewBag.Error = "API bağlantısı kurulamadı.";

                return View(new List<AdminProductViewModel>());
            }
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
        [RequestSizeLimit(6 * 1024 * 1024)]
        public async Task<IActionResult> Create(
            AdminProductFormViewModel model)
        {
            model.ImageUrl = null;
            ModelState.Remove(nameof(model.ImageUrl));

            if (!ModelState.IsValid)
            {
                await LoadCategories(model.CategoryId);

                return View(model);
            }

            var client = CreateApiClient();
            string? uploadedImage = null;

            try
            {
                uploadedImage = await SaveImageAsync(model.ImageFile);

                if (!ModelState.IsValid)
                {
                    await LoadCategories(model.CategoryId);

                    return View(model);
                }

                model.ImageUrl = uploadedImage;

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
                    DeleteUploadedImage(uploadedImage);

                    return await LoginAgain();
                }

                if (response.StatusCode == HttpStatusCode.Forbidden)
                {
                    DeleteUploadedImage(uploadedImage);

                    return RedirectToAction(
                        "AccessDenied", "Account");
                }

                if (!response.IsSuccessStatusCode)
                {
                    if (response.StatusCode == HttpStatusCode.BadRequest)
                    {
                        DeleteUploadedImage(uploadedImage);
                    }

                    model.ImageUrl = null;

                    ModelState.AddModelError(
                        "", "Ürün kaydedilemedi. Ürün listesini kontrol edip fotoğrafı yeniden seçiniz.");

                    await LoadCategories(model.CategoryId);

                    return View(model);
                }

                TempData["Success"] =
                    "Ürün başarıyla oluşturuldu.";

                return RedirectToAction(nameof(Index));
            }
            catch (HttpRequestException)
            {
                model.ImageUrl = null;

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
        [RequestSizeLimit(6 * 1024 * 1024)]
        public async Task<IActionResult> Edit(
            [FromRoute] int id, AdminProductFormViewModel model)
        {
            if (id <= 0 || id != model.Id)
            {
                return BadRequest();
            }

            var client = CreateApiClient();

            string? oldImage = null;
            string? uploadedImage = null;

            ModelState.Remove(nameof(model.ImageUrl));
            model.ImageUrl = null;

            try
            {
                // Mevcut fotoğrafı API üzerinden al
                var currentResponse = await client.GetAsync(
                    $"api/Products/admin/{id}");

                if (currentResponse.StatusCode ==
                    HttpStatusCode.Unauthorized)
                {
                    return await LoginAgain();
                }

                if (currentResponse.StatusCode ==
                    HttpStatusCode.Forbidden)
                {
                    return RedirectToAction(
                        "AccessDenied", "Account");
                }

                if (currentResponse.StatusCode ==
                    HttpStatusCode.NotFound)
                {
                    return NotFound("Ürün bulunamadı.");
                }

                if (!currentResponse.IsSuccessStatusCode)
                {
                    return StatusCode(502,
                        "Mevcut ürün bilgileri yüklenemedi.");
                }

                var currentProduct = await currentResponse.Content
                    .ReadFromJsonAsync<AdminProductViewModel>();

                if (currentProduct == null)
                {
                    return NotFound();
                }

                oldImage = currentProduct.ImageUrl;
                model.ImageUrl = oldImage;

                if (!ModelState.IsValid)
                {
                    await LoadCategories(model.CategoryId);

                    return View(model);
                }

                uploadedImage = await SaveImageAsync(model.ImageFile);

                if (!ModelState.IsValid)
                {
                    await LoadCategories(model.CategoryId);

                    return View(model);
                }

                model.ImageUrl = uploadedImage ?? oldImage;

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
                    DeleteUploadedImage(uploadedImage);

                    return await LoginAgain();
                }

                if (response.StatusCode == HttpStatusCode.Forbidden)
                {
                    DeleteUploadedImage(uploadedImage);

                    return RedirectToAction(
                        "AccessDenied", "Account");
                }

                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    DeleteUploadedImage(uploadedImage);

                    return NotFound("Ürün bulunamadı.");
                }

                if (!response.IsSuccessStatusCode)
                {
                    if (response.StatusCode == HttpStatusCode.BadRequest)
                    {
                        DeleteUploadedImage(uploadedImage);
                    }

                    model.ImageUrl = oldImage;

                    ModelState.AddModelError(
                        "", "Ürün güncellenemedi. Bilgileri kontrol edip fotoğrafı yeniden seçiniz.");

                    await LoadCategories(model.CategoryId);

                    return View(model);
                }

                TempData["Success"] =
                    "Ürün başarıyla güncellendi.";

                return RedirectToAction(nameof(Index));
            }
            catch (HttpRequestException)
            {
                model.ImageUrl = oldImage;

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
