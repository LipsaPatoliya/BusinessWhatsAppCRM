using BusinessWhatsapp.Models;
using Microsoft.AspNetCore.Mvc;

namespace BusinessWhatsapp.Controllers
{
    public class AuthorizationController : Controller
    {
        [HttpGet]
        public IActionResult Signin()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Signin(Login login)
        {
            return RedirectToAction("Index", "Home");
        }
        public IActionResult Logout()
        {
            return RedirectToAction("Signin", "Authorization");
        }
    }
}
