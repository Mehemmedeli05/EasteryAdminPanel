using EasteryAdminPanel.Data;
using Microsoft.AspNetCore.Mvc;

namespace EasteryAdminPanel.Controllers
{
    public class HomeController : Controller
    {
        private ChefDbContext _context { get; }
        public HomeController(ChefDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View(_context.Chefs.Where(p=>!p.IsDeleted));
        }
    }
}
