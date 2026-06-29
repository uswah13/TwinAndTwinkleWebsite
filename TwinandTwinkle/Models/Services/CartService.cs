using Microsoft.EntityFrameworkCore;
using TwinandTwinkle.Data;
using TwinandTwinkle.Models;
using TwinandTwinkle.Models.Interfaces;

namespace TwinandTwinkle.Models.Services
{
    public class CartService : ICartService
    {
        private readonly ApplicationDbContext _context;

        public CartService(ApplicationDbContext context)
        {
            _context = context;
        }

       
        public async Task<Cart> GetUserCartAsync(string userId)
        {
            var cart = await _context.Carts
                .Include(c => c.Items)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
            {
                cart = new Cart
                {
                    UserId = userId,
                    Items = new List<CartItem>()
                };

                _context.Carts.Add(cart);
                await _context.SaveChangesAsync();
            }

            return cart;
        }

        
        public async Task AddToCartAsync(string userId, int productId, string customizationNote = null)
        {
            var cart = await GetUserCartAsync(userId);

            var item = cart.Items.FirstOrDefault(i =>
                i.ProductId == productId &&
                i.CustomizationNote == customizationNote);

            if (item != null)
            {
                item.Quantity += 1;
            }
            else
            {
                var product = await _context.Products.FindAsync(productId);
                if (product == null) return;

                cart.Items.Add(new CartItem
                {
                    ProductId = productId,
                    Quantity = 1,
                    UnitPrice = product.Price,
                    CustomizationNote = customizationNote
                });
            }

            await _context.SaveChangesAsync();
        }

        
        public async Task IncreaseQuantityAsync(int cartItemId)
        {
            var item = await _context.CartItems.FindAsync(cartItemId);
            if (item == null) return;

            item.Quantity += 1;
            await _context.SaveChangesAsync();
        }

        
        public async Task DecreaseQuantityAsync(int cartItemId)
        {
            var item = await _context.CartItems.FindAsync(cartItemId);
            if (item == null) return;

            item.Quantity -= 1;

            if (item.Quantity <= 0)
                _context.CartItems.Remove(item);

            await _context.SaveChangesAsync();
        }

        
        public async Task RemoveItemAsync(int cartItemId)
        {
            var item = await _context.CartItems.FindAsync(cartItemId);
            if (item == null) return;

            _context.CartItems.Remove(item);
            await _context.SaveChangesAsync();
        }

        
        public async Task ClearCartAsync(string userId)
        {
            var cart = await _context.Carts
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null) return;

            _context.CartItems.RemoveRange(cart.Items);
            await _context.SaveChangesAsync();
        }
    }
}
