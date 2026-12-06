using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BuyukanneOrguleri.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddInitialProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "CreatedAt", "Description", "ImageUrl", "IsActive", "Name", "Price", "Stock" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 10, 30, 0, 0, 0, 0, DateTimeKind.Utc), "El emeğiyle hazırlanan kırmızı örgü gül buketi.", "/images/products/orgu-gul-buketi.jpg", true, "Örgü Gül Buketi", 750m, 10 },
                    { 2, 2, new DateTime(2026, 10, 30, 0, 0, 0, 0, DateTimeKind.Utc), "Sevimli ve renkli örgü papatyalardan oluşan buket.", "/images/products/orgu-papatya-buketi.jpg", true, "Örgü Papatya Buketi", 650m, 8 },
                    { 3, 3, new DateTime(2026, 10, 30, 0, 0, 0, 0, DateTimeKind.Utc), "Farklı renklerde el emeği örgü çiçeklerden oluşan özel buket.", "/images/products/renkli-bahar-buketi.jpg", true, "Renkli Bahar Buketi", 900m, 5 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
