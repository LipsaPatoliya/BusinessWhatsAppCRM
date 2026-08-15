using Microsoft.AspNetCore.Mvc;

namespace BusinessWhatsapp.Controllers
{
    public class ManagementTemplatesController : Controller
    {
        public IActionResult ManagementTemplates()
        {
            return View();
        }
        public IActionResult TemplatesDetail()
        {
            return View();
        }
        public IActionResult TemplateGroupDetail()
        {
            return View();
        }
    }
}
