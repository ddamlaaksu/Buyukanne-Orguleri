using System.ComponentModel.DataAnnotations;

namespace BuyukanneOrguleri.Web.Models
{
    public class AdminOrderStatusViewModel
    {
        [Range(1, int.MaxValue)]
        public int Id { get; set; }

        [Required(ErrorMessage = "Sipariş durumu zorunludur.")]
        [RegularExpression(
            "^(Pending|Preparing|Shipped|Delivered)$",
            ErrorMessage = "Geçersiz sipariş durumu.")]
        [Display(Name = "Sipariş Durumu")]
        public string Status { get; set; } = string.Empty;
    }
}