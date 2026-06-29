using Microsoft.AspNetCore.Mvc;
using TwinandTwinkle.Data;
using TwinandTwinkle.Models.ViewModel;
using Microsoft.EntityFrameworkCore;
using TwinandTwinkle.Models;

namespace TwinandTwinkle.ViewComponents
{
    public class OrderTableViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _context;

        public OrderTableViewComponent(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            // Fetch all orders with items and related products
            var orders = await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .ToListAsync();

            var orderDetails = orders.Select(o => new OrderDetail
            {
                Id = o.Id,
                CustomerEmail = o.Email,
                Total = o.Total,
                Status = o.Status,
                OrderDate = o.OrderDate,
                Items = o.OrderItems.Select(oi => new OrderItemViewModel
                {
                    ProductName = oi.Product.Name,
                    Quantity = oi.Quantity,
                    Price = oi.UnitPrice,

                    // ✅ Pull customization note from OrderItem
                    CustomizationNote = string.IsNullOrEmpty(oi.CustomizationNote) ? "None" : oi.CustomizationNote
                }).ToList()
            }).ToList();

            var model = new OrderTableViewModel { Orders = orderDetails };

            return View(model);
        }

    }
}
