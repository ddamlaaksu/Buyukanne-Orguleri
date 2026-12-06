
using System;

namespace BuyukanneOrguleri.Api.Dtos
{
    public class OrderDto
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string ShippingAddress { get; set; } = string.Empty;

        public decimal TotalAmount { get; set; }

        public string Status { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public List<OrderItemDto> Items { get; set; }
            = new List<OrderItemDto>();
    }
}
