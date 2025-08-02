using Microsoft.AspNetCore.Mvc;

namespace LogBook.Controllers
{
    public class LogKeeperController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
