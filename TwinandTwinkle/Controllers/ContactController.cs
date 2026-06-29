using Microsoft.AspNetCore.Mvc;
using TwinandTwinkle.Models;
using TwinandTwinkle.Models.Services;
using TwinandTwinkle.Models.Interfaces;

namespace TwinandTwinkle.Controllers
{
    public class ContactController : Controller
    {
        private readonly IContactService _contactService;

        public ContactController(IContactService contactService)
        {
            _contactService = contactService;
        }

        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult SendMessage(Contact msg)
        {
            if (ModelState.IsValid)
            {
                _contactService.SubmitContact(msg);
                ViewBag.Message = "Thank you for your message! We'll get back to you soon.";
            }
            return View("Index");
        }
    }
}
