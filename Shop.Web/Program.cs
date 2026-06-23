using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Shop.Data;
using Shop.Data.Models;
using Shop.Data.Seed;
using Shop.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Добавляем сервисы для контроллеров и представлений
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<FavoriteService>();
// Настройка подключения к базе данных
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ============================================================
// НАСТРОЙКА IDENTITY
// ============================================================
builder.Services.AddDefaultIdentity<User>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequiredLength = 6;
})
.AddRoles<IdentityRole<int>>()
.AddEntityFrameworkStores<ApplicationDbContext>();
// ============================================================

// Регистрируем сервисы
builder.Services.AddScoped<CartService>();
builder.Services.AddScoped<TrackingService>();
builder.Services.AddScoped<RecommendationService>();
var app = builder.Build();

// Настройка конвейера HTTP-запросов
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

// ============================================================
// СОЗДАНИЕ БАЗЫ ДАННЫХ И ЗАПОЛНЕНИЕ ДАННЫМИ
// ============================================================
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    // ВКЛЮЧАЕМ СОЗДАНИЕ БАЗЫ ДАННЫХ
    dbContext.Database.EnsureCreated();

    // Добавляем тестовые товары
    DataSeeder.Seed(dbContext);
}
// ============================================================

app.Run();