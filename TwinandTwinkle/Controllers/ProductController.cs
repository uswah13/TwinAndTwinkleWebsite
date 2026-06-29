using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using TwinandTwinkle.Models;
using TwinandTwinkle.Models.Interfaces;
using TwinandTwinkle.Models.Services;



namespace TwinandTwinkle.Controllers
{
    public class ProductController : Controller
    {


        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        // All Products
        public IActionResult Index()
        {
            var products = _productService.GetAllProducts();

            return View(products);
        }

        // Product Details
        public IActionResult Details(int id)
        {
            var product = _productService.GetProductById(id);
            if (product == null) return NotFound();

            // Related products
            var relatedProducts = _productService.GetAllProducts()
                                    .Where(p => p.Id != product.Id)
                                    .Take(3)
                                    .ToList();

            ViewData["RelatedProducts"] = relatedProducts;

            return View(product); 
        }
    }
 }

