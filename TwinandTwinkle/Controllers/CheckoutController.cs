using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using TwinandTwinkle.Data;
using TwinandTwinkle.Hubs;
using TwinandTwinkle.Models;
using TwinandTwinkle.Models.Interfaces;
using TwinandTwinkle.Models.ViewModel;

namespace TwinandTwinkle.Controllers
{
    [Authorize(Policy = "UserOnly")]
    public class CheckoutController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly IOrderService _orderService;
        private readonly IHubContext<OrderHub> _hubContext;

        public CheckoutController(
            UserManager<IdentityUser> userManager,
            ApplicationDbContext context,
            IOrderService orderService, IHubContext<OrderHub> hubContext)
        {
            _userManager = userManager;
            _context = context;
            _orderService = orderService;
            _hubContext = hubContext;
        }

        //Checkout
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var cart = await _context.Carts
                .Include(c => c.Items)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null || !cart.Items.Any())
                return RedirectToAction("Index", "Cart");

            var vm = new CheckoutViewModel
            {
                CartItems = cart.Items.ToList()
            };
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> PlaceOrder(CheckoutViewModel model)
        {
            
            if (!ModelState.IsValid)
            {
               
                var userIdInvalid = _userManager.GetUserId(User);
                var cartInvalid = await _context.Carts
                    .Include(c => c.Items)
                    .ThenInclude(i => i.Product)
                    .FirstOrDefaultAsync(c => c.UserId == userIdInvalid);

                var vmInvalid = new CheckoutViewModel
                {
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    Email = model.Email,
                    Phone = model.Phone,
                    ShippingAddress = model.ShippingAddress,
                    City = model.City,
                    PostalCode = model.PostalCode,
                    PaymentMethod = model.PaymentMethod,
                    CartItems = cartInvalid?.Items.ToList() ?? new List<CartItem>()
                };

                return View("Index", vmInvalid);
            }

            var userId = _userManager.GetUserId(User);
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var cart = await _context.Carts
                .Include(c => c.Items)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null || !cart.Items.Any())
                return RedirectToAction("Index", "Cart");

            
            var order = await _orderService.CreateOrderAsync(
                userId,
                cart.Items.ToList(),
                model.FirstName,
                model.LastName,
                model.Email,
                model.Phone,
                model.ShippingAddress,
                model.City,
                model.PostalCode,
                model.PaymentMethod
            );

            //for hub
            await _hubContext.Clients.Group("Admin")
                .SendAsync("ReceiveOrderNotification",
                    $"New order #{order.Id} placed");

            
            _context.CartItems.RemoveRange(cart.Items);
            await _context.SaveChangesAsync();

            return RedirectToAction("Success", new { orderId = order.Id });
        }



        //Success
        public async Task<IActionResult> Success(int orderId)
        {
            if (orderId <= 0)
                return RedirectToAction("Index", "Home");

            var order = await _orderService.GetOrderByIdAsync(orderId);
            if (order == null)
                return RedirectToAction("Index", "Home");
            ViewBag.OrderMessage = $"Your order #{order.Id} was placed successfully!";
            return View(order);
        }
    }
}

