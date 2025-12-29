using Microsoft.EntityFrameworkCore;
using ShopHub.Models;

namespace ShopHub.Data
{
    public class ShopHubContext : DbContext
    {
        public ShopHubContext(DbContextOptions<ShopHubContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
    }

}
