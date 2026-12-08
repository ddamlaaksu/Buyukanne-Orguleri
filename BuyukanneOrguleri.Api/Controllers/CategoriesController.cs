
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using BuyukanneOrguleri.Data.Context;
using BuyukanneOrguleri.Core.Entities;
using BuyukanneOrguleri.Core.Interfaces;
using BuyukanneOrguleri.Api.Dtos;

namespace BuyukanneOrguleri.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly BuyukanneDbContext _context;
        private readonly IGenericRepository<Category> _categoryRepository;

        public CategoriesController(
            BuyukanneDbContext context,
            IGenericRepository<Category> categoryRepository)
        {
            _context = context;
            _categoryRepository = categoryRepository;
        }

        // Aktif kategorileri listeleme
        [HttpGet]
        public async Task<IActionResult> GetAllCategories()
        {
            var categories = await _categoryRepository.GetAllAsync();

            var result = categories
                .Where(c => c.IsActive)
                .Select(c => new
                {
                    c.Id,
                    c.Name,
                    c.Description,
                    c.IsActive
                })
                .ToList();

            return Ok(result);
        }

        // Yönetici için tüm kategorileri listeleme
        [HttpGet("admin")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAdminCategories()
        {
            var categories = await _context.Categories
                .AsNoTracking()
                .OrderByDescending(c => c.Id)
                .Select(c => new
                {
                    c.Id,
                    c.Name,
                    c.Description,
                    c.IsActive,
                    ProductCount = c.Products.Count()
                })
                .ToListAsync();

            return Ok(categories);
        }

        // Kategori detayını getirme
        [HttpGet("admin/{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAdminCategoryById(int id)
        {
            var category = await _context.Categories
                .AsNoTracking()
                .Where(c => c.Id == id)
                .Select(c => new
                {
                    c.Id,
                    c.Name,
                    c.Description,
                    c.IsActive,
                    ProductCount = c.Products.Count()
                })
                .FirstOrDefaultAsync();

            if (category == null)
            {
                return NotFound(new
                {
                    message = "Kategori bulunamadı."
                });
            }

            return Ok(category);
        }

        // Yeni kategori oluşturma
        [HttpPost("admin")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateCategory(
            [FromBody] CategoryFormDto dto)
        {
            var name = dto.Name.Trim();

            var exists = await _context.Categories
                .AnyAsync(c => c.Name.ToLower() == name.ToLower());

            if (exists)
            {
                return BadRequest(new
                {
                    message = "Bu isimde bir kategori zaten mevcut."
                });
            }

            var category = new Category
            {
                Name = name,
                Description = dto.Description?.Trim(),
                IsActive = dto.IsActive
            };

            await _categoryRepository.AddAsync(category);

            await _categoryRepository.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetAdminCategoryById),
                new { id = category.Id },
                new
                {
                    message = "Kategori başarıyla oluşturuldu.",
                    id = category.Id
                });
        }

        // Kategori güncelleme
        [HttpPut("admin/{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateCategory(
            int id, [FromBody] CategoryFormDto dto)
        {
            var category = await _categoryRepository.GetByIdAsync(id);

            if (category == null)
            {
                return NotFound(new
                {
                    message = "Kategori bulunamadı."
                });
            }

            var name = dto.Name.Trim();

            var exists = await _context.Categories
                .AnyAsync(c =>
                    c.Id != id &&
                    c.Name.ToLower() == name.ToLower());

            if (exists)
            {
                return BadRequest(new
                {
                    message = "Bu isimde başka bir kategori mevcut."
                });
            }

            category.Name = name;
            category.Description = dto.Description?.Trim();
            category.IsActive = dto.IsActive;

            _categoryRepository.Update(category);

            await _categoryRepository.SaveChangesAsync();

            return Ok(new
            {
                message = "Kategori başarıyla güncellendi."
            });
        }

        // Kategoriyi pasife alma
        [HttpDelete("admin/{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);

            if (category == null)
            {
                return NotFound(new
                {
                    message = "Kategori bulunamadı."
                });
            }

            category.IsActive = false;

            _categoryRepository.Update(category);

            await _categoryRepository.SaveChangesAsync();

            return Ok(new
            {
                message = "Kategori başarıyla pasife alındı."
            });
        }
    }
}
