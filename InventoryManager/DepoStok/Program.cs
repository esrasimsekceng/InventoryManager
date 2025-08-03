using DepoStok.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = false).AddEntityFrameworkStores<AppDbContext>();

builder.Services.AddControllersWithViews();

// YENÝ EKLENEN SATIR: Razor Pages desteðini ekler (Login, Register sayfalarý için)
builder.Services.AddRazorPages();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// YENÝ EKLENEN SATIR: Kimlik doðrulama sistemini aktif eder.
// Bu satýr UseRouting() ve UseAuthorization() arasýnda olmalýdýr.
app.UseAuthentication();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dashboard}/{action=Index}/{id?}");

// YENÝ EKLENEN SATIR: Razor Pages'in adreslerini (URL) sisteme tanýtýr.
app.MapRazorPages();

app.Run();