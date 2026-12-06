
using BuyukanneOrguleri.Core.Entities;

namespace BuyukanneOrguleri.Business.Services
{
    public interface IOrderService
    {
        Task<Order> CreateOrderAsync(
            string userId,
            string fullName,
            string phoneNumber,
            string shippingAddress,
            List<OrderItem> items);

        Task<List<Order>> GetMyOrdersAsync(string userId);

        Task<Order?> GetOrderByIdAsync(
            int orderId,
            string userId);

        Task<List<Order>> GetAllOrdersAsync();

        Task<bool> UpdateOrderStatusAsync(
            int orderId,
            string status);
    }
}
