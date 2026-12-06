
using System.ComponentModel.DataAnnotations;

namespace BuyukanneOrguleri.Api.Dtos
{
    public class CreateOrderItemDto
    {
        [Range(1, int.MaxValue,
            ErrorMessage = "Geçerli bir ürün seçiniz.")]
        public int ProductId { get; set; }

        [Range(1, 100,
            ErrorMessage = "Ürün adedi 1 ile 100 arasında olmalıdır.")]
        public int Quantity { get; set; }
    }
}
