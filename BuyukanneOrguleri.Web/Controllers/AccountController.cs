
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using BuyukanneOrguleri.Web.Models;
using System.Security.Claims;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace BuyukanneOrguleri.Web.Controllers;

public class AccountController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public AccountController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    // Kayıt olma sayfası
    [HttpGet]
    [AllowAnonymous]
    public IActionResult Register()
    {
        return View();
    }

    // Kayıt olma işlemi
    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var client = _httpClientFactory.CreateClient("Api");

        var response = await client.PostAsJsonAsync(
            "api/Auth/register",
            new
            {
                model.Email,
                model.Password
            });

        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError(
                string.Empty,
                "Kayıt işlemi başarısız. E-posta adresinizi ve şifrenizi kontrol ediniz.");

            return View(model);
        }

        TempData["Success"] = "Kaydınız başarıyla oluşturuldu. Giriş yapabilirsiniz.";

        return RedirectToAction("Login");
    }

    // Giriş yapma sayfası
    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login()
    {
        return View();
    }

    // Giriş yapma işlemi
    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var client = _httpClientFactory.CreateClient("Api");

        var response = await client.PostAsJsonAsync(
            "api/Auth/login",
            new
            {
                model.Email,
                model.Password
            });

        if (!response.IsSuccessStatusCode)
        {
            ModelState.AddModelError(
                string.Empty,
                "Giriş yapılamadı. Bilgilerinizi kontrol ediniz.");

            return View(model);
        }

        var token = await response.Content
            .ReadFromJsonAsync<TokenResponse>();

        if (token == null ||
            string.IsNullOrWhiteSpace(token.AccessToken) ||
            token.ExpiresIn <= 0)
        {
            ModelState.AddModelError(
                string.Empty,
                "Oturum oluşturulamadı.");

            return View(model);
        }

        // API üzerinden kullanıcı bilgilerini alma
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(
                "Bearer", token.AccessToken);

        var userResponse = await client.GetAsync("api/Auth/me");

        if (!userResponse.IsSuccessStatusCode)
        {
            ModelState.AddModelError(
                string.Empty,
                "Kullanıcı bilgileri alınamadı.");

            return View(model);
        }

        var user = await userResponse.Content
            .ReadFromJsonAsync<UserResponse>();

        if (user == null ||
            string.IsNullOrWhiteSpace(user.Id) ||
            string.IsNullOrWhiteSpace(user.Email))
        {
            ModelState.AddModelError(
                string.Empty,
                "Kullanıcı bilgileri bulunamadı.");

            return View(model);
        }

        // Kullanıcı kimlik bilgileri
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(ClaimTypes.Name, user.Email),
            new Claim(ClaimTypes.Email, user.Email)
        };

        // API tarafından doğrulanan kullanıcı rolleri
        foreach (var role in user.Roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var identity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme);

        var principal = new ClaimsPrincipal(identity);

        // Tokenı sunucu tarafında saklama
        HttpContext.Session.SetString(
            "AccessToken", token.AccessToken);

        // Kullanıcı oturumu oluşturma
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties
            {
                IsPersistent = false,
                ExpiresUtc = DateTimeOffset.UtcNow.AddSeconds(
                    Math.Min(token.ExpiresIn, 3600))
            });

        return RedirectToAction("Index", "Home");
    }

    // Çıkış yapma işlemi
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        HttpContext.Session.Clear();

        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);

        return RedirectToAction("Index", "Home");
    }

    // Yetkisiz erişim sayfası
    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }

    // API token modeli
    private class TokenResponse
    {
        public string AccessToken { get; set; } = string.Empty;
        public int ExpiresIn { get; set; }
    }

    // API kullanıcı bilgileri modeli
    private class UserResponse
    {
        public string Id { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public List<string> Roles { get; set; } = new();
    }
}
