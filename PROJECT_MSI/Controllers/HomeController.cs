using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PROJECT_MSI.Models;
using CosplayRentalWeb.Data;
using Microsoft.EntityFrameworkCore;

namespace PROJECT_MSI.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            var categories = _context.Categories.Include(c => c.Products).ToList();
            var latestProducts = _context.Products
                .OrderByDescending(p => p.Id)
                .Take(6)
                .ToList();

            ViewBag.Categories = categories;
            ViewBag.LatestProducts = latestProducts;

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
