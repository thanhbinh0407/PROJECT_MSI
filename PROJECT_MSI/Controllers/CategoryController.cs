using CosplayRentalWeb.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PROJECT_MSI.Models;

namespace PROJECT_MSI.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ApplicationDbContext _db;

        public CategoryController(ApplicationDbContext db)
        {
            _db = db;
        }

        public IActionResult Index()
        {
            var cate = _db.Categories.ToList();
            return View(cate);
        }

        public IActionResult Details(int id)
        {
            var Cate = _db.Categories.FirstOrDefault(p => p.Id == id);
            if (Cate == null)
                return NotFound();

            return View(Cate);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(string Name)
        {
            var pro = new Category
            {
                Name = Name,
               
            };
            _db.Categories.Add(pro);
            _db.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
