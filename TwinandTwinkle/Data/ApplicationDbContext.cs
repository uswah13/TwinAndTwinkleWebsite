using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TwinandTwinkle.Models;

namespace TwinandTwinkle.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Contact> Contacts { get; set; }


        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            
            builder.Entity<Cart>()
                .HasIndex(c => c.UserId)
                .IsUnique();

            
            builder.Entity<Cart>()
                .HasMany(c => c.Items)
                .WithOne(i => i.Cart)
                .HasForeignKey(i => i.CartId)
                .OnDelete(DeleteBehavior.Cascade);

            
            builder.Entity<CartItem>()
                .HasIndex(i => new { i.CartId, i.ProductId, i.CustomizationNote })
                .IsUnique();

            builder.Entity<CartItem>()
                .Property(i => i.UnitPrice)
                .HasColumnType("decimal(18,2)");
        }

    }
}
