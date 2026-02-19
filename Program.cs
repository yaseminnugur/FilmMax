using FilmMax.Data;

using FilmMax.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// MVC'yi aktif et
builder.Services.AddControllersWithViews();

// SQLite bağlantısını ayarla
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite("Data Source=filmmax.db"));
builder.Services.AddDistributedMemoryCache(); // <-- bu olmazsa session patlar
builder.Services.AddSession();                // session'ı aktif et


var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    FilmMax.Data.SeedData.Initialize(context);
}


// Orta katmanlar
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

// Rota ayarı
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
// Startup.cs > ConfigureServices içine:
builder.Services.AddSession();
// Startup.cs > Configure içine:
