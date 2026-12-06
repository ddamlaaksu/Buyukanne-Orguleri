using System.ComponentModel.DataAnnotations;

namespace BuyukanneOrguleri.Web.Models
{
    public class AdminCategoryFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Kategori adı zorunludur.")]
        [StringLength(100, ErrorMessage = "Kategori adı en fazla 100 karakter olabilir.")]
        [Display(Name = "Kategori Adı")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Kategori açıklaması en fazla 500 karakter olabilir.")]
        [Display(Name = "Kategori Açıklaması")]
        public string? Description { get; set; }

        [Display(Name = "Kategori Aktif")]
        public bool IsActive { get; set; } = true;
    }
}