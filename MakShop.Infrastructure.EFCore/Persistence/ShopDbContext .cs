using MakShop.Domain.Core.Entities;
using MakShop.Infrastructure.EFCore.Congirations;
using Microsoft.EntityFrameworkCore;


namespace MakShop.Infrastructure.EFCore.Persistence;

public class ShopDbContext : DbContext
{
    public ShopDbContext(DbContextOptions<ShopDbContext> options) : base(options) { }

    public DbSet<Product> Products { get; set; } = null!;
    public DbSet<Category> Categories { get; set; } = null!;
    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Cart> Carts { get; set; } = null!;
    public DbSet<CartItem> CartItems { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfiguration(new ProductConfig());
        builder.ApplyConfiguration(new UserConfig());
        builder.ApplyConfiguration(new CategoryConfig());
        builder.ApplyConfiguration(new CartConfig());
        builder.ApplyConfiguration(new CartItemConfig());



        builder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "کتاب" },
            new Category { Id = 2, Name = "الکترونیک" }
        );

        builder.Entity<Product>().HasData(
            new Product { Id = 1, Title = "کتاب آموزش سی شارپ", ShortDescription = "آموزش مقدماتی تا پیشرفته", Price = 120000, Stock = 10, CategoryId = 1, ImageUrl = "/images/book1.jpg" },
            new Product { Id = 2, Title = "هدفون بی سیم", ShortDescription = "کیفیت صدای عالی", Price = 850000, Stock = 5, CategoryId = 2, ImageUrl = "/images/headphone.jpg" }
        );

        builder.Entity<User>().HasData(
            new User { Id = 1, Username = "user1", PasswordHash = "hashedpassword", Wallet = 1000000 }
        );
    }
}


