using Microsoft.AspNetCore.Mvc;
using TwinandTwinkle.Models;
using TwinandTwinkle.Models.Services;


namespace TwinandTwinkle.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Register()
        {
            
            return View();
        }

        [HttpPost]
        public IActionResult Login()
        {
            
            return View();
        }
    }
}
