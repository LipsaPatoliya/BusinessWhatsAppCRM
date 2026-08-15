using Microsoft.AspNetCore.Mvc;

namespace BusinessWhatsapp.Controllers
{
    public class ChatController : Controller
    {
        public IActionResult Chat()
        {
            return View();
        }
    }
}
