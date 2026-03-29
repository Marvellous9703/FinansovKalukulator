using Microsoft.AspNetCore.Mvc;

namespace FinansovKalkulator.Controllers
{
    public class HelpController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}