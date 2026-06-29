using TwinandTwinkle.Models;

namespace TwinandTwinkle.Models.Interfaces
{
    public interface ICartService
    {
        // Get full cart for a user
        Task<Cart> GetUserCartAsync(string userId);

        // Add product to cart (default quantity = 1)
        Task AddToCartAsync(string userId, int productId, string customizationNote = null);

        // Quantity controls
        Task IncreaseQuantityAsync(int cartItemId);
        Task DecreaseQuantityAsync(int cartItemId);

        // Remove / clear
        Task RemoveItemAsync(int cartItemId);
        Task ClearCartAsync(string userId);
    }
}
