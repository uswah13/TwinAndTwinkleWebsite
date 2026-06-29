using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using TwinandTwinkle.Data;
using TwinandTwinkle.Models;
using TwinandTwinkle.Models.Interfaces;
using TwinandTwinkle.Models.Services;

namespace TwinandTwinkle.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IAdminService _adminService;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ApplicationDbContext _context;

        public AdminController(
            IAdminService adminService,
            UserManager<IdentityUser> userManager,
            ApplicationDbContext context)
        {
            _adminService = adminService;
            _userManager = userManager;
            _context = context;
        }

        // Main dashboard / index
        public async Task<IActionResult> Index()
        {
            var products = await _adminService.GetAllProductsAsync();
            return View(products); 
        }

        
        public IActionResult AddProduct()
        {
            return PartialView("_AddProduct");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddProduct(
    Product product,
    List<IFormFile> GalleryFiles)
        {
            if (!ModelState.IsValid)
            {
                var products = await _adminService.GetAllProductsAsync();
                return View("Index", products);
            }

            await _adminService.AddProductAsync(product, null, GalleryFiles);
            return RedirectToAction("Index");
        }





        //editroduct 
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _adminService.GetProductByIdAsync(id);
            if (product == null) return NotFound();

            return PartialView("_UpdateProduct", product);
        }

        [HttpPost("Update")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(Product product, IFormFile ImageFile, List<IFormFile> GalleryFiles)
        {
            if (ModelState.IsValid)
            {
                await _adminService.UpdateProductAsync(product, ImageFile, GalleryFiles);
                return RedirectToAction("Index");
            }

            return View("Index", await _adminService.GetAllProductsAsync());
        }


        //delete Product
        public async Task<IActionResult> Delete(int id)
        {
            await _adminService.DeleteProductAsync(id);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> CustomerDetails(string userId)
        {
            if (string.IsNullOrEmpty(userId))
                return NotFound();

            var user = await _userManager.Users
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
                return NotFound();

            var orders = await _context.Orders
                .Where(o => o.UserId == userId)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .OrderByDescending(o => o.OrderDate) 
                .Select(o => new
                {
                    o.Id,
                    o.Total,
                    o.Status,
                    o.OrderDate,
                    Items = o.OrderItems.Select(oi => new
                    {
                        ProductName = oi.Product.Name,
                        Quantity = oi.Quantity,
                        UnitPrice = oi.UnitPrice
                    }).ToList()
                })
                .ToListAsync();

            ViewBag.Orders = orders;

            return View(user);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateOrderStatus(int orderId, string status)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order == null) return NotFound();

            order.Status = status;
            _context.Update(order);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index"); 
        }

    }
}



