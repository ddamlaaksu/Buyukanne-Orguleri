
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using System.ComponentModel.DataAnnotations;
using BuyukanneOrguleri.Api.Dtos;
using BuyukanneOrguleri.Business.Services;
using BuyukanneOrguleri.Core.Entities;

namespace BuyukanneOrguleri.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        // Giriş yapan kullanıcının kimliğini alma
        private string? GetUserId()
        {
            return User.FindFirstValue(
                ClaimTypes.NameIdentifier);
        }

        // Yeni sipariş oluşturma
        [HttpPost]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> CreateOrder(
            [FromBody] CreateOrderDto dto)
        {
            var userId = GetUserId();

            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            if (dto.Items.Any(x => x == null))
                return BadRequest(new
                {
                    message = "Geçersiz ürün bilgisi."
                });

            try
            {
                var items = dto.Items.Select(x =>
                    new OrderItem
                    {
                        ProductId = x.ProductId,
                        Quantity = x.Quantity
                    }).ToList();

                var order = await _orderService.CreateOrderAsync(
                    userId,
                    dto.FullName,
                    dto.PhoneNumber,
                    dto.ShippingAddress,
                    items);

                return CreatedAtAction(
                    nameof(GetOrderById),
                    new { id = order.Id },
                    MapToDto(order));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

        // Müşterinin kendi siparişlerini listeleme
        [HttpGet("my")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> GetMyOrders()
        {
            var userId = GetUserId();

            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            var orders = await _orderService
                .GetMyOrdersAsync(userId);

            return Ok(orders.Select(MapToDto).ToList());
        }

        // Müşterinin kendi sipariş detayını getirme
        [HttpGet("{id:int}")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            var userId = GetUserId();

            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            var order = await _orderService
                .GetOrderByIdAsync(id, userId);

            if (order == null)
                return NotFound(new
                {
                    message = "Sipariş bulunamadı."
                });

            return Ok(MapToDto(order));
        }

        // Yönetici için tüm siparişleri listeleme
        [HttpGet("admin")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllOrders()
        {
            var orders = await _orderService
                .GetAllOrdersAsync();

            return Ok(orders.Select(MapToDto).ToList());
        }

        // Yönetici için sipariş durumu güncelleme
        [HttpPut("admin/{id:int}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateOrderStatus(
            int id,
            [FromBody] UpdateOrderStatusRequest request)
        {
            var allowedStatuses = new[]
            {
                "Pending",
                "Preparing",
                "Shipped",
                "Delivered"
            };

            if (!allowedStatuses.Contains(request.Status))
                return BadRequest(new
                {
                    message = "Geçersiz sipariş durumu."
                });

            var result = await _orderService
                .UpdateOrderStatusAsync(id, request.Status);

            if (!result)
                return NotFound(new
                {
                    message = "Sipariş bulunamadı."
                });

            return Ok(new
            {
                message = "Sipariş durumu başarıyla güncellendi."
            });
        }

        // Entity modelini DTO modeline dönüştürme
        private static OrderDto MapToDto(Order order)
        {
            return new OrderDto
            {
                Id = order.Id,
                FullName = order.FullName,
                PhoneNumber = order.PhoneNumber,
                ShippingAddress = order.ShippingAddress,
                TotalAmount = order.TotalAmount,
                Status = order.Status,
                CreatedAt = order.CreatedAt,

                Items = order.OrderItems.Select(x =>
                    new OrderItemDto
                    {
                        Id = x.Id,
                        ProductId = x.ProductId,
                        ProductName = x.ProductName,
                        Quantity = x.Quantity,
                        UnitPrice = x.UnitPrice,
                        TotalPrice = x.TotalPrice
                    }).ToList()
            };
        }

        public class UpdateOrderStatusRequest
        {
            [Required]
            public string Status { get; set; } = string.Empty;
        }
    }
}
