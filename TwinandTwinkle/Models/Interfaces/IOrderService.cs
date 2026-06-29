namespace TwinandTwinkle.Models.Interfaces
{
    public interface IOrderService
    {

        //for checkoutcontroller
        Task<Order> CreateOrderAsync(string userId, List<CartItem> cartItems, string firstName, string lastName,
                               string email, string phone, string shippingAddress, string city, string postalCode,
                               string paymentMethod);
        Task<Order> GetOrderByIdAsync(int orderId);


        //for ordercontroller
        Task<List<Order>> GetOrdersByUserAsync(string userId);
    }
}
