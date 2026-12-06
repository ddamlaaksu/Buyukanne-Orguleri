using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using BuyukanneOrguleri.Data.Context;
using BuyukanneOrguleri.Api.Dtos;
using BuyukanneOrguleri.Core.Entities;

namespace BuyukanneOrguleri.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly BuyukanneDbContext _context;

        public ProductsController(BuyukanneDbContext context)
        {
            _context = context;
        }

        // Müşteriler için aktif ürünleri listeleme
        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            var products = await _context.Products
                .AsNoTracking()
                .Where(p => p.IsActive &&
                            p.Category != null &&
                            p.Category.IsActive)
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    Stock = p.Stock,
                    ImageUrl = p.ImageUrl,
                    CategoryId = p.CategoryId,
                    CategoryName = p.Category!.Name
                })
                .ToListAsync();

            return Ok(products);
        }

        // Müşteriler için ürün detayı
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            var product = await _context.Products
                .AsNoTracking()
                .Where(p => p.Id == id &&
                            p.IsActive &&
                            p.Category != null &&
                            p.Category.IsActive)
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    Stock = p.Stock,
                    ImageUrl = p.ImageUrl,
                    CategoryId = p.CategoryId,
                    CategoryName = p.Category!.Name
                })
                .FirstOrDefaultAsync();

            if (product == null)
            {
                return NotFound("Ürün bulunamadı.");
            }

            return Ok(product);
        }

        // ADMIN - Aktif ve pasif tüm ürünleri listeleme
        [HttpGet("admin")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAdminProducts()
        {
            var products = await _context.Products
                .AsNoTracking()
                .OrderByDescending(p => p.Id)
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.Description,
                    p.Price,
                    p.Stock,
                    p.ImageUrl,
                    p.CategoryId,
                    CategoryName = p.Category!.Name,
                    p.IsActive,
                    p.CreatedAt
                })
                .ToListAsync();

            return Ok(products);
        }

        // ADMIN - ID'ye göre ürün getirme
        [HttpGet("admin/{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAdminProductById(int id)
        {
            var product = await _context.Products
                .AsNoTracking()
                .Where(p => p.Id == id)
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.Description,
                    p.Price,
                    p.Stock,
                    p.ImageUrl,
                    p.CategoryId,
                    CategoryName = p.Category!.Name,
                    p.IsActive,
                    p.CreatedAt
                })
                .FirstOrDefaultAsync();

            if (product == null)
            {
                return NotFound(new
                {
                    message = "Ürün bulunamadı."
                });
            }

            return Ok(product);
        }

        // ADMIN - Yeni ürün ekleme
        [HttpPost("admin")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateProduct(
            [FromBody] ProductFormDto dto)
        {
            var categoryExists = await _context.Categories
                .AnyAsync(c => c.Id == dto.CategoryId &&
                               c.IsActive);

            if (!categoryExists)
            {
                return BadRequest(new
                {
                    message = "Geçerli ve aktif bir kategori seçiniz."
                });
            }

            var product = new Product
            {
                Name = dto.Name.Trim(),
                Description = dto.Description.Trim(),
                Price = decimal.Round(dto.Price, 2),
                Stock = dto.Stock,
                ImageUrl = dto.ImageUrl?.Trim(),
                CategoryId = dto.CategoryId,
                IsActive = dto.IsActive,
                CreatedAt = DateTime.UtcNow
            };

            _context.Products.Add(product);

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetAdminProductById),
                new { id = product.Id },
                new
                {
                    message = "Ürün başarıyla oluşturuldu.",
                    id = product.Id
                });
        }

        // ADMIN - Ürün düzenleme
        [HttpPut("admin/{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateProduct(
            int id,
            [FromBody] ProductFormDto dto)
        {
            var product = await _context.Products
                .FindAsync(id);

            if (product == null)
            {
                return NotFound(new
                {
                    message = "Ürün bulunamadı."
                });
            }

            var categoryExists = await _context.Categories
                .AnyAsync(c => c.Id == dto.CategoryId &&
                               c.IsActive);

            if (!categoryExists)
            {
                return BadRequest(new
                {
                    message = "Geçerli ve aktif bir kategori seçiniz."
                });
            }

            product.Name = dto.Name.Trim();
            product.Description = dto.Description.Trim();
            product.Price = decimal.Round(dto.Price, 2);
            product.Stock = dto.Stock;
            product.ImageUrl = dto.ImageUrl?.Trim();
            product.CategoryId = dto.CategoryId;
            product.IsActive = dto.IsActive;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Ürün başarıyla güncellendi."
            });
        }

        // ADMIN - Ürünü satıştan kaldırma (Soft Delete)
        [HttpDelete("admin/{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products
                .FindAsync(id);

            if (product == null)
            {
                return NotFound(new
                {
                    message = "Ürün bulunamadı."
                });
            }

            product.IsActive = false;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Ürün başarıyla satıştan kaldırıldı."
            });
        }
    }
}