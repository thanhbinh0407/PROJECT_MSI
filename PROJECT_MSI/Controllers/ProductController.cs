using CosplayRentalWeb.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PROJECT_MSI.Models;

namespace PROJECT_MSI.Controllers
{
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _db;

        public ProductController(ApplicationDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            var ren = _db.Products.Include(p => p.Category).ToList(); //.Include(p => p.Category)
            return View(ren);
        }

        public IActionResult Details(int id)
        {
            var product = _db.Products.Include(p => p.Category).FirstOrDefault(p => p.Id == id);
            if (product == null)
                return NotFound();

            return View(product);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create( string Name, decimal PricePerDay, string Description, int QuantityAvailable, string Status, string ImageUrl, int CategoryId)
        {
            var pro = new Product
            {
                Name = Name,
                PricePerDay = PricePerDay,
                Description = Description,
                QuantityAvailable = QuantityAvailable,
                Status = Status,
                ImageUrl = ImageUrl,
                CategoryId = CategoryId // Assuming a default category for simplicity
            };
            _db.Products.Add(pro);
            _db.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
