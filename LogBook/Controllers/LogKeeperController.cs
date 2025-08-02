using LogBook.Data;
using Microsoft.AspNetCore.Mvc;
using LogBook.Models;

namespace LogBook.Controllers
{
    public class LogKeeperController : Controller
    {
        private readonly ApplicationDbContext _db;

        public LogKeeperController(ApplicationDbContext database)
        {
            _db = database;
        }
        public IActionResult Index()
        {
            List<LogKeeper> logBooks = _db.LogKeepers.OrderByDescending(x => x.Id).ToList();

            return View(logBooks);
        }
    }
}
