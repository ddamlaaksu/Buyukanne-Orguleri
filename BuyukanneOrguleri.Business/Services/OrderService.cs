
using System.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using BuyukanneOrguleri.Core.Entities;
using BuyukanneOrguleri.Data.Context;

namespace BuyukanneOrguleri.Business.Services
{
    public class OrderService : IOrderService
    {
        private readonly BuyukanneDbContext _context;

        public OrderService(BuyukanneDbContext context)
        {
            _context = context;
        }

        // Yeni sipariş oluşturma
        public async Task<Order> CreateOrderAsync(
            string userId,
            string fullName,
            string phoneNumber,
            string shippingAddress,
            List<OrderItem> items)
        {
            if (items == null || items.Count == 0 || items.Count > 100)
                throw new InvalidOperationException(
                    "Geçersiz sepet.");

            if (items.Any(x => x.ProductId <= 0 ||
                               x.Quantity <= 0 ||
                               x.Quantity > 100))
                throw new InvalidOperationException(
                    "Geçersiz ürün veya ürün adedi.");

            // Aynı ürünleri birleştirme
            var groupedItems = items
                .GroupBy(x => x.ProductId)
                .Select(g => new
                {
                    ProductId = g.Key,
                    Quantity = g.Sum(x => x.Quantity)
                })
                .ToList();

            if (groupedItems.Any(x => x.Quantity > 100))
                throw new InvalidOperationException(
                    "Bir üründen en fazla 100 adet alınabilir.");

            // Sipariş ve stok işlemlerini güvenli şekilde gerçekleştirme
            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                var order = new Order
                {
                    UserId = userId,
                    FullName = fullName.Trim(),
                    PhoneNumber = phoneNumber.Trim(),
                    ShippingAddress = shippingAddress.Trim(),
                    Status = "Pending",
                    CreatedAt = DateTime.UtcNow,
                    TotalAmount = 0
                };

                foreach (var item in groupedItems)
                {
                    var product = await _context.Products
                        .Include(p => p.Category)
                        .FirstOrDefaultAsync(p =>
                            p.Id == item.ProductId &&
                            p.IsActive &&
                            p.Category != null &&
                            p.Category.IsActive);

                    if (product == null)
                        throw new InvalidOperationException(
                            "Ürün bulunamadı veya satışta değil.");

                    if (product.Stock < item.Quantity)
                        throw new InvalidOperationException(
                            $"{product.Name} için yeterli stok bulunmuyor.");

                    if (product.Price < 0)
                        throw new InvalidOperationException(
                            "Geçersiz ürün fiyatı.");

                    var orderItem = new OrderItem
                    {
                        ProductId = product.Id,
                        ProductName = product.Name,
                        Quantity = item.Quantity,
                        UnitPrice = product.Price,
                        TotalPrice = product.Price * item.Quantity
                    };

                    order.OrderItems.Add(orderItem);

                    // Toplam sipariş tutarı
                    order.TotalAmount += orderItem.TotalPrice;

                    // Stok miktarını azaltma
                    product.Stock -= item.Quantity;
                }

                _context.Orders.Add(order);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return order;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                _context.ChangeTracker.Clear();

                if (ex is PostgresException
                    {
                        SqlState: "40001" or "40P01"
                    } ||
                    ex.InnerException is PostgresException
                    {
                        SqlState: "40001" or "40P01"
                    })
                {
                    throw new InvalidOperationException(
                        "Stok bilgileri değişti. Lütfen tekrar deneyiniz.",
                        ex);
                }

                throw;
            }
        }

        // Müşterinin kendi siparişlerini listeleme
        public async Task<List<Order>> GetMyOrdersAsync(
            string userId)
        {
            return await _context.Orders
                .AsNoTracking()
                .Include(o => o.OrderItems)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        // Müşterinin kendi sipariş detayını getirme
        public async Task<Order?> GetOrderByIdAsync(
            int orderId,
            string userId)
        {
            return await _context.Orders
                .AsNoTracking()
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o =>
                    o.Id == orderId &&
                    o.UserId == userId);
        }

        // Yönetici için tüm siparişleri listeleme
        public async Task<List<Order>> GetAllOrdersAsync()
        {
            return await _context.Orders
                .AsNoTracking()
                .Include(o => o.OrderItems)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        // Sipariş durumunu güncelleme
        public async Task<bool> UpdateOrderStatusAsync(
            int orderId,
            string status)
        {
            var allowedStatuses = new[]
            {
                "Pending",
                "Preparing",
                "Shipped",
                "Delivered"
            };

            if (!allowedStatuses.Contains(status))
                return false;

            var order = await _context.Orders
                .FindAsync(orderId);

            if (order == null)
                return false;

            order.Status = status;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
