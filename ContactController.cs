using Microsoft.AspNetCore.Mvc;
using PersonalWebsite.Models;

namespace PersonalWebsite.Controllers
{
    public class ContactController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(ContactViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Here you could send email (SMTP, SendGrid, etc.)
                // For now we just show thank you
                return RedirectToAction("ThankYou");
            }
            return View(model);
        }

        public IActionResult ThankYou()
        {
            return View();
        }
    }
}