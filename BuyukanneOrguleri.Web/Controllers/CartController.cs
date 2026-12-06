
using Microsoft.AspNetCore.Mvc;
using BuyukanneOrguleri.Web.Models;
using System.Text.Json;
using System.Net.Http.Json;

namespace BuyukanneOrguleri.Web.Controllers;

public class CartController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public CartController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    // Sepeti Session üzerinden getirme
    private List<CartItemViewModel> GetCart()
    {
        var cart = HttpContext.Session.GetString("Cart");

        return cart == null
            ? new List<CartItemViewModel>()
            : JsonSerializer.Deserialize<List<CartItemViewModel>>(cart)
              ?? new List<CartItemViewModel>();
    }

    // Sepeti Session'a kaydetme
    private void SaveCart(List<CartItemViewModel> cart)
    {
        HttpContext.Session.SetString(
            "Cart", JsonSerializer.Serialize(cart));
    }

    // Sepeti görüntüleme
    public IActionResult Index()
    {
        return View(GetCart());
    }

    // Sepete ürün ekleme ve adet artırma
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int id)
    {
        var client = _httpClientFactory.CreateClient("Api");

        var response = await client.GetAsync($"api/Products/{id}");

        if (!response.IsSuccessStatusCode)
            return NotFound();

        var product = await response.Content
            .ReadFromJsonAsync<ProductViewModel>();

        if (product == null)
            return NotFound();

        var cart = GetCart();

        var existingItem = cart.FirstOrDefault(
            x => x.ProductId == id);

        if (product.Stock <= (existingItem?.Quantity ?? 0))
        {
            TempData["Error"] = "Yeterli stok bulunmuyor.";
            return RedirectToAction("Index");
        }

        if (existingItem != null)
        {
            existingItem.Quantity++;
        }
        else
        {
            cart.Add(new CartItemViewModel
            {
                ProductId = product.Id,
                Name = product.Name,
                Price = product.Price,
                ImageUrl = product.ImageUrl,
                Quantity = 1
            });
        }

        SaveCart(cart);

        return RedirectToAction("Index");
    }

    // Sepetteki ürünün adedini azaltma
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Decrease(int id)
    {
        var cart = GetCart();

        var item = cart.FirstOrDefault(x => x.ProductId == id);

        if (item != null)
        {
            item.Quantity--;

            if (item.Quantity <= 0)
            {
                cart.Remove(item);
            }
        }

        SaveCart(cart);

        return RedirectToAction("Index");
    }

    // Sepetten ürün silme
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Remove(int id)
    {
        var cart = GetCart();

        cart.RemoveAll(x => x.ProductId == id);

        SaveCart(cart);

        return RedirectToAction("Index");
    }
}
