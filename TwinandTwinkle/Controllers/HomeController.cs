using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using TwinandTwinkle.Models;
using TwinandTwinkle.Models.Interfaces;
using TwinandTwinkle.Models.Services;

namespace TwinandTwinkle.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IProductService _productService;

        public HomeController(ILogger<HomeController> logger, IProductService productService)
        {
            _logger = logger;
            _productService = productService;
        }

        
        public IActionResult Index()
        {
            // Get all products
            var allProducts = _productService.GetAllProducts();

            
            var featured = allProducts.Take(4).ToList();

            return View(featured);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
