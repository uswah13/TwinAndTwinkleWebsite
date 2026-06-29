using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TwinandTwinkle.Data;
using TwinandTwinkle.Models;
using TwinandTwinkle.Models.ViewModel;

namespace TwinandTwinkle.ViewComponents
{
    public class DashBoardViewComponent:ViewComponent
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public DashBoardViewComponent(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var totalProducts = await _context.Products.CountAsync();
            var totalOrders = await _context.Orders.CountAsync();
            var totalCustomers = await _userManager.Users.CountAsync();

            var model = new DashBoardViewModel
            {
                TotalProducts = totalProducts,
                TotalOrders = totalOrders,
                TotalCustomers = totalCustomers
            };

            return View(model);
        }
    }
}
