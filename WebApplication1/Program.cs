using MakShop.Application.AppService;
using MakShop.Domain.Core.Contract.AppService;
using MakShop.Domain.Core.Contract.Repository;
using MakShop.Domain.Core.Contract.Service;
using MakShop.Domain.Service.Servoce;
using MakShop.Infrastructure.EFCore.Persistence;
using MakShop.Infrastructure.EFCore.Repository;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// DbContext
var connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=MakShopDb;Trusted_Connection=True;TrustServerCertificate=True;";
builder.Services.AddDbContext<ShopDbContext>(options =>
    options.UseSqlServer(connectionString));

// Repository 
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();

// Service 
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();

// AppService 
builder.Services.AddScoped<ICatalogAppService, CatalogAppService>();
builder.Services.AddScoped<IProductAppService, ProductAppService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
