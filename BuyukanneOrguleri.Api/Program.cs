
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using BuyukanneOrguleri.Data.Context;
using BuyukanneOrguleri.Business.Services;
using BuyukanneOrguleri.Core.Interfaces;
using BuyukanneOrguleri.Data.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Controller servisleri
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

// PostgreSQL bağlantısı
builder.Services.AddDbContext<BuyukanneDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// Generic Repository servisi
builder.Services.AddScoped(
    typeof(IGenericRepository<>),
    typeof(GenericRepository<>));

// Business servisleri
builder.Services.AddScoped<IOrderService, OrderService>();

// Identity servisleri
builder.Services.AddIdentityCore<IdentityUser>(options =>
{
    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = false;

    options.User.RequireUniqueEmail = true;

    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan =
        TimeSpan.FromMinutes(5);
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<BuyukanneDbContext>()
.AddSignInManager()
.AddDefaultTokenProviders();

// Token tabanlı kimlik doğrulama
builder.Services.AddAuthentication(IdentityConstants.BearerScheme)
    .AddBearerToken(IdentityConstants.BearerScheme);

builder.Services.AddAuthorization();

// OpenAPI servisi
builder.Services.AddOpenApi();

var app = builder.Build();

// Roller ve yönetici hesabı
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider
        .GetRequiredService<RoleManager<IdentityRole>>();

    var userManager = scope.ServiceProvider
        .GetRequiredService<UserManager<IdentityUser>>();

    string[] roles = { "Admin", "Customer" };

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            var result = await roleManager.CreateAsync(
                new IdentityRole(role));

            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Rol oluşturulamadı: {role}");
            }
        }
    }

    // Yönetici bilgilerini User Secrets üzerinden alma
    var adminEmail = app.Configuration["Admin:Email"];
    var adminPassword = app.Configuration["Admin:Password"];

    if (!string.IsNullOrWhiteSpace(adminEmail) &&
        !string.IsNullOrWhiteSpace(adminPassword))
    {
        var admin = await userManager.FindByEmailAsync(adminEmail);

        if (admin == null)
        {
            admin = new IdentityUser
            {
                UserName = adminEmail,
                Email = adminEmail
            };

            var result = await userManager.CreateAsync(
                admin, adminPassword);

            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    "Yönetici hesabı oluşturulamadı: " +
                    string.Join(", ", result.Errors.Select(
                        e => e.Description)));
            }

            var roleResult = await userManager.AddToRoleAsync(
                admin, "Admin");

            if (!roleResult.Succeeded)
            {
                await userManager.DeleteAsync(admin);

                throw new InvalidOperationException(
                    "Yönetici rolü atanamadı.");
            }

            Console.WriteLine(
                "Yönetici hesabı başarıyla oluşturuldu!");
        }
        else if (!await userManager.IsInRoleAsync(admin, "Admin"))
        {
            throw new InvalidOperationException(
                "Yönetici e-postası başka bir hesap tarafından kullanılıyor.");
        }
    }
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

// Veritabanı bağlantı kontrolü
app.MapGet("/api/health/database", async (BuyukanneDbContext db) =>
{
    var canConnect = await db.Database.CanConnectAsync();

    return canConnect
        ? Results.Ok("PostgreSQL bağlantısı başarılı!")
        : Results.Problem("PostgreSQL bağlantısı kurulamadı.");
});

app.MapControllers();

app.Run();