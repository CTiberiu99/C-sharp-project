using Microsoft.EntityFrameworkCore;
using OnlineShop.Models;

namespace OnlineShop.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Product> Products { get; set; }
    public DbSet<CartItem> CartItems { get; set; }
    public DbSet<Cart> Carts { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seed initial products
        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Shirt", Description = "Cotton blend", Price = 10, Category = "Shirts", Stock = 50, ImageUrl = "" },
            new Product { Id = 2, Name = "Jeans", Description = "Dark blue denim", Price = 20, Category = "Pants", Stock = 30, ImageUrl = "" },
            new Product { Id = 3, Name = "Shoes", Description = "Comfortable sneakers", Price = 30, Category = "Shoes", Stock = 25, ImageUrl = "" }
        );
    }
}

