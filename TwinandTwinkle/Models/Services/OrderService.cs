using Microsoft.EntityFrameworkCore;
using TwinandTwinkle.Data;
using TwinandTwinkle.Models;
using TwinandTwinkle.Models.Interfaces;

namespace TwinandTwinkle.Services
{
    public class OrderService : IOrderService
    {
        private readonly ApplicationDbContext _context;

        public OrderService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Order> CreateOrderAsync(string userId, List<CartItem> cartItems, string firstName, string lastName,
                                                  string email, string phone, string shippingAddress, string city, string postalCode,
                                                  string paymentMethod)
        {
            if (cartItems == null || !cartItems.Any())
                throw new ArgumentException("Cart is empty");

            decimal subtotal = cartItems.Sum(c => c.UnitPrice * c.Quantity);
            decimal tax = subtotal * 0.0m; 
            decimal total = subtotal + tax;

            var order = new Order
            {
                UserId = userId,
                FirstName = firstName,
                LastName = lastName,
                Email = email,
                Phone = phone,
                ShippingAddress = shippingAddress,
                City = city,
                PostalCode = postalCode,
                PaymentMethod = paymentMethod,
                SubTotal = subtotal,
                Tax = tax,
                Total = total,
                Status = "Pending",
                OrderDate = DateTime.Now,
                OrderItems = cartItems.Select(c => new OrderItem
                {
                    ProductId = c.ProductId,
                    Quantity = c.Quantity,
                    UnitPrice = c.UnitPrice
                }).ToList()
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            return order;
        }

        public async Task<Order> GetOrderByIdAsync(int orderId)
        {
            return await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == orderId);
        }

        public async Task<List<Order>> GetOrdersByUserAsync(string userId)
        {
            return await _context.Orders
                .Where(o => o.UserId == userId)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
        }
    }
}
