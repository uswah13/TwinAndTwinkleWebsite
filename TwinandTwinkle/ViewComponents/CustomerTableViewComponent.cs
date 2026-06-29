using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TwinandTwinkle.Data;
using TwinandTwinkle.Models.ViewModel;

namespace TwinandTwinkle.ViewComponents
{
    public class CustomerTableViewComponent:ViewComponent
    {
         private readonly UserManager<IdentityUser> _userManager;
        private readonly ApplicationDbContext _context;

        public CustomerTableViewComponent(
            UserManager<IdentityUser> userManager,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }
      
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var users = await _userManager.Users.ToListAsync();

            var customers = users.Select(u => new CustomerRowViewModel
            {
                UserId = u.Id,
                Email = u.Email,
                TotalOrders = _context.Orders.Count(o => o.UserId == u.Id)


            }).ToList();

            return View(customers);
        }
    }
}
