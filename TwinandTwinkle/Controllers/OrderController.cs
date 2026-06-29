using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using TwinandTwinkle.Data;
using TwinandTwinkle.Hubs;
using TwinandTwinkle.Models.Interfaces;
using TwinandTwinkle.Models.Services;

namespace TwinandTwinkle.Controllers
{
    [Authorize(Policy = "UserOnly")]
    public class OrderController : Controller
    {
        private readonly IAuthorizationService _authorizationService;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IOrderService _orderService;
        private readonly IHubContext<OrderHub> _hubContext;

        public OrderController(UserManager<IdentityUser> userManager, IOrderService orderService,
                                                                      IHubContext<OrderHub> hubContext,
                                                                       IAuthorizationService authorizationService)
        {
            _userManager = userManager;
            _orderService = orderService;
            _hubContext = hubContext;
            _authorizationService = authorizationService;
        }

        public async Task<IActionResult> Details()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login", "Account");

            var orders = await _orderService.GetOrdersByUserAsync(user.Id);
            return View(orders);
        }
    }
 }
