using System.Globalization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using Parapharmacie.Web.Areas.Identity.Data;
using Parapharmacie.Web.Data;
using Parapharmacie.Web.Models;
using Parapharmacie.Web.Services;

// Culture française (dates jj/MM/aaaa) avec le point comme séparateur décimal,
// pour que la validation côté client et côté serveur acceptent le même format.
var culture = new CultureInfo("fr-FR");
culture.NumberFormat.NumberDecimalSeparator = ".";
culture.NumberFormat.NumberGroupSeparator = " ";
CultureInfo.DefaultThreadCurrentCulture = culture;
CultureInfo.DefaultThreadCurrentUICulture = culture;

var builder = WebApplication.CreateBuilder(args);

// ---------- Services (avant Build) ----------
var connexion = builder.Configuration.GetConnectionString("ParapharmacieConnection");

// DbContext métier et DbContext Identity : même base de données
builder.Services.AddDbContext<ParapharmacieContext>(options => options.UseSqlServer(connexion));
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connexion));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
        options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultUI()
    .AddDefaultTokenProviders();

// Durée de validité des liens de confirmation / réinitialisation
builder.Services.Configure<DataProtectionTokenProviderOptions>(options =>
    options.TokenLifespan = TimeSpan.FromHours(2));

builder.Services.AddTransient<IEmailSender, EmailSender>();

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

var app = builder.Build();

// ---------- Base de données et données initiales ----------
await SeedData.InitialiserAsync(app);

// ---------- Middlewares (après Build, dans l'ordre) ----------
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

app.Run();
