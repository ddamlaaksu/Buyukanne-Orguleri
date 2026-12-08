
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace BuyukanneOrguleri.Web.Models;

public class CheckoutViewModel
{
    [Required(ErrorMessage = "Ad soyad alanı zorunludur.")]
    [StringLength(100)]
    [Display(Name = "Ad Soyad")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Telefon numarası zorunludur.")]
    [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz.")]
    [StringLength(20)]
    [Display(Name = "Telefon Numarası")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Teslimat adresi zorunludur.")]
    [StringLength(500)]
    [Display(Name = "Teslimat Adresi")]
    public string ShippingAddress { get; set; } = string.Empty;

    // Demo ödeme bilgileri

    [Required(ErrorMessage = "Ödeme yöntemi seçiniz.")]
    [RegularExpression("^DemoCard$")]
    [Display(Name = "Ödeme Yöntemi")]
    public string PaymentMethod { get; set; } = "DemoCard";

    [Required(ErrorMessage = "Demo ödemeyi onaylayınız.")]
    [RegularExpression("^TEST$", ErrorMessage = "Demo ödemeyi onaylayınız.")]
    [Display(Name = "Demo Ödeme Onayı")]
    public string DemoPaymentConfirmation { get; set; } = string.Empty;

    // Sepet bilgileri

    [BindNever]
    public List<CartItemViewModel> CartItems { get; set; }
        = new List<CartItemViewModel>();

    public decimal TotalAmount =>
        CartItems.Sum(x => x.TotalPrice);
}
