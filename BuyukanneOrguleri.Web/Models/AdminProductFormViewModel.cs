using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using BuyukanneOrguleri.Web.ModelBinders;

namespace BuyukanneOrguleri.Web.Models
{
    public class AdminProductFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ürün adı zorunludur.")]
        [StringLength(150)]
        [Display(Name = "Ürün Adı")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ürün açıklaması zorunludur.")]
        [StringLength(2000)]
        [Display(Name = "Ürün Açıklaması")]
        public string Description { get; set; } = string.Empty;

        [ModelBinder(BinderType = typeof(TurkishDecimalModelBinder))]
        [Range(typeof(decimal), "0.01", "1000000",
            ParseLimitsInInvariantCulture = true,
            ConvertValueInInvariantCulture = true,
            ErrorMessage = "Geçerli bir fiyat giriniz.")]
        [Display(Name = "Ürün Fiyatı (TL)")]
        public decimal Price { get; set; }

        [Range(0, 100000,
            ErrorMessage = "Geçerli bir stok miktarı giriniz.")]
        [Display(Name = "Stok Miktarı")]
        public int Stock { get; set; }

        [StringLength(500)]
        [Display(Name = "Mevcut Ürün Görseli")]
        public string? ImageUrl { get; set; }

        [Display(Name = "Ürün Fotoğrafı Yükle")]
        public IFormFile? ImageFile { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Lütfen bir kategori seçiniz.")]
        [Display(Name = "Kategori")]
        public int CategoryId { get; set; }

        [Display(Name = "Satışa Açık")]
        public bool IsActive { get; set; } = true;
    }
}