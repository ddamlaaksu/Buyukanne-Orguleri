
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using BuyukanneOrguleri.Core.Entities;

namespace BuyukanneOrguleri.Data.Context
{
    public class BuyukanneDbContext : IdentityDbContext
    {
        public BuyukanneDbContext(
            DbContextOptions<BuyukanneDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Fiyat alanlarının hassasiyeti
            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Order>()
                .Property(o => o.TotalAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<OrderItem>()
                .Property(o => o.UnitPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<OrderItem>()
                .Property(o => o.TotalPrice)
                .HasPrecision(18, 2);

            // Sipariş ve sipariş detayları ilişkisi
            modelBuilder.Entity<OrderItem>()
                .HasOne(o => o.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(o => o.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // Ürün ve sipariş detayları ilişkisi
            modelBuilder.Entity<OrderItem>()
                .HasOne(o => o.Product)
                .WithMany()
                .HasForeignKey(o => o.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // Sipariş ve kullanıcı ilişkisi
            modelBuilder.Entity<Order>()
                .HasOne<Microsoft.AspNetCore.Identity.IdentityUser>()
                .WithMany()
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Kategoriler için başlangıç verileri
            modelBuilder.Entity<Category>().HasData(
                new Category
                {
                    Id = 1,
                    Name = "Gül Buketleri",
                    Description = "El emeği örgü gül buketleri",
                    IsActive = true
                },
                new Category
                {
                    Id = 2,
                    Name = "Papatya Buketleri",
                    Description = "Sevimli örgü papatya buketleri",
                    IsActive = true
                },
                new Category
                {
                    Id = 3,
                    Name = "Karışık Buketler",
                    Description = "Farklı çiçeklerden oluşan özel buketler",
                    IsActive = true
                }
            );

            // Ürünler için başlangıç verileri
            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    Id = 1,
                    Name = "Örgü Gül Buketi",
                    Description = "El emeğiyle hazırlanan kırmızı örgü gül buketi.",
                    Price = 750,
                    Stock = 10,
                    ImageUrl = "/images/products/orgu-gul-buketi.jpg",
                    CategoryId = 1,
                    IsActive = true,
                    CreatedAt = new DateTime(
                        2026, 10, 30, 0, 0, 0,
                        DateTimeKind.Utc)
                },
                new Product
                {
                    Id = 2,
                    Name = "Örgü Papatya Buketi",
                    Description = "Sevimli ve renkli örgü papatyalardan oluşan buket.",
                    Price = 650,
                    Stock = 8,
                    ImageUrl = "/images/products/orgu-papatya-buketi.jpg",
                    CategoryId = 2,
                    IsActive = true,
                    CreatedAt = new DateTime(
                        2026, 10, 30, 0, 0, 0,
                        DateTimeKind.Utc)
                },
                new Product
                {
                    Id = 3,
                    Name = "Renkli Bahar Buketi",
                    Description = "Farklı renklerde el emeği örgü çiçeklerden oluşan özel buket.",
                    Price = 900,
                    Stock = 5,
                    ImageUrl = "/images/products/renkli-bahar-buketi.jpg",
                    CategoryId = 3,
                    IsActive = true,
                    CreatedAt = new DateTime(
                        2026, 10, 30, 0, 0, 0,
                        DateTimeKind.Utc)
                }
            );
        }
    }
}
