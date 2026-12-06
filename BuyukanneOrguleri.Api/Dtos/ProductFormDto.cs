using System.ComponentModel.DataAnnotations;

namespace BuyukanneOrguleri.Api.Dtos
{
    public class ProductFormDto
    {
        [Required(ErrorMessage = "Ürün adı zorunludur.")]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ürün açıklaması zorunludur.")]
        [StringLength(2000)]
        public string Description { get; set; } = string.Empty;

        [Range(typeof(decimal), "0.01", "1000000",
            ParseLimitsInInvariantCulture = true,
            ConvertValueInInvariantCulture = true,
            ErrorMessage = "Geçerli bir ürün fiyatı giriniz.")]
        public decimal Price { get; set; }

        [Range(0, 100000,
            ErrorMessage = "Geçerli bir stok miktarı giriniz.")]
        public int Stock { get; set; }

        [StringLength(500)]
        public string? ImageUrl { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "Lütfen bir kategori seçiniz.")]
        public int CategoryId { get; set; }

        public bool IsActive { get; set; } = true;
    }
}