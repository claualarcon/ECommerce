using ECommerce.Module.Cart.Models;
using Microsoft.EntityFrameworkCore;
using CartModel = ECommerce.Module.Cart.Models.Cart;

namespace ECommerce.Module.Cart.Data
{
    public class CartDbContext : DbContext
    {
        public CartDbContext(DbContextOptions<CartDbContext> options)
            : base(options)
        {
        }

        public DbSet<CartModel> Carts => Set<CartModel>();
        public DbSet<CartItem> CartItems => Set<CartItem>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Cart -> CartItem (1:N)
            modelBuilder.Entity<CartItem>()
                .HasOne(ci => ci.Cart)
                .WithMany(c => c.Items)
                .HasForeignKey(ci => ci.CartId)
                .OnDelete(DeleteBehavior.Cascade);

            // Order -> OrderItem (1:N)
            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.Items)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // Índice único en OrderNumber
            modelBuilder.Entity<Order>()
                .HasIndex(o => o.OrderNumber)
                .IsUnique();

            // Índice en UserId para Cart (búsquedas más rápidas)
            modelBuilder.Entity<CartModel>()
                .HasIndex(c => c.UserId);

            // Índice en UserId para Order (búsquedas más rápidas)
            modelBuilder.Entity<Order>()
                .HasIndex(o => o.UserId);
        }
    }
}
