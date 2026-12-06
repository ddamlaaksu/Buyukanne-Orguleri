
using System.ComponentModel.DataAnnotations;

namespace BuyukanneOrguleri.Api.Dtos
{
    public class CreateOrderDto
    {
        [Required(ErrorMessage = "Ad soyad zorunludur.")]
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telefon numarası zorunludur.")]
        [Phone(ErrorMessage = "Geçerli bir telefon numarası giriniz.")]
        [MaxLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Teslimat adresi zorunludur.")]
        [MaxLength(500)]
        public string ShippingAddress { get; set; } = string.Empty;

        [Required]
        [MinLength(1, ErrorMessage = "Sepetiniz boş olamaz.")]
        [MaxLength(100)]
        public List<CreateOrderItemDto> Items { get; set; }
            = new List<CreateOrderItemDto>();
    }
}
