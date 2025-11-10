using CosplayRentalWeb.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PROJECT_MSI.Models;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace PROJECT_MSI.Controllers
{
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _db;

        public ProductController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET: Hiển thị danh sách sản phẩm
        public IActionResult Index()
        {
            var products = _db.Products.Include(p => p.Category).ToList();
            return View(products);
        }

        // GET: Hiển thị chi tiết sản phẩm
        public async Task<IActionResult> Details(int id)
        {
            var product = await _db.Products
                .Include(p => p.Reviews)
                .ThenInclude(r => r.User)
                .Include(p => p.Reviews)
                .ThenInclude(r => r.Interactions)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }
        //public IActionResult Details(int id)
        //{
        //    var product = _db.Products
        //        .Include(p => p.Category)
        //        .Include(p => p.Reviews)
        //        .ThenInclude(r => r.User)
        //        .FirstOrDefault(p => p.Id == id);

        //    if (product == null) return NotFound();
        //    return View(product);
        //}

        // GET: Hiển thị form tạo sản phẩm
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewBag.Categories = _db.Categories.ToList();
            return View(new Product());
        }

        // POST: Xử lý tạo sản phẩm mới
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(Product product, IFormFile? imageFile)
        {
            if (ModelState.IsValid)
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    if (imageFile.Length > 2 * 1024 * 1024)
                    {
                        ModelState.AddModelError("imageFile", "Ảnh không được lớn hơn 2MB.");
                    }
                    else
                    {
                        string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                        Directory.CreateDirectory(uploadsFolder);

                        string fileName = Guid.NewGuid() + Path.GetExtension(imageFile.FileName);
                        string filePath = Path.Combine(uploadsFolder, fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await imageFile.CopyToAsync(stream);
                        }

                        product.ImagePath = "/uploads/" + fileName;
                    }
                }

                if (ModelState.IsValid)
                {
                    _db.Add(product);
                    await _db.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
            }

            ViewBag.Categories = _db.Categories.ToList();
            return View(product);
        }

        // GET: Hiển thị form chỉnh sửa sản phẩm
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int id)
        {
            var product = _db.Products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return NotFound();

            ViewBag.Categories = _db.Categories.ToList();
            return View(product);
        }

        // POST: Xử lý chỉnh sửa sản phẩm
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, Product product, IFormFile? imageFile)
        {
            if (id != product.Id)
                return BadRequest();

            if (ModelState.IsValid)
            {
                var existingProduct = _db.Products.FirstOrDefault(p => p.Id == id);
                if (existingProduct == null)
                    return NotFound();

                existingProduct.Name = product.Name;
                existingProduct.PricePerDay = product.PricePerDay;
                existingProduct.Description = product.Description;
                existingProduct.QuantityAvailable = product.QuantityAvailable;
                existingProduct.Status = product.Status;
                existingProduct.CategoryId = product.CategoryId;

                if (imageFile != null && imageFile.Length > 0)
                {
                    if (imageFile.Length > 2 * 1024 * 1024)
                    {
                        ModelState.AddModelError("imageFile", "Ảnh không được lớn hơn 2MB.");
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(existingProduct.ImagePath))
                        {
                            var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", existingProduct.ImagePath.TrimStart('/'));
                            if (System.IO.File.Exists(oldFilePath))
                                System.IO.File.Delete(oldFilePath);
                        }

                        string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                        Directory.CreateDirectory(uploadsFolder);

                        string fileName = Guid.NewGuid() + Path.GetExtension(imageFile.FileName);
                        string filePath = Path.Combine(uploadsFolder, fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await imageFile.CopyToAsync(stream);
                        }

                        existingProduct.ImagePath = "/uploads/" + fileName;
                    }
                }

                if (ModelState.IsValid)
                {
                    await _db.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
            }

            ViewBag.Categories = _db.Categories.ToList();
            return View(product);
        }

        // GET: Hiển thị form xác nhận xóa sản phẩm
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var product = _db.Products.Include(p => p.Category).FirstOrDefault(p => p.Id == id);
            if (product == null)
                return NotFound();

            return View(product);
        }

        // POST: Xử lý xóa sản phẩm
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = _db.Products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return NotFound();

            if (!string.IsNullOrEmpty(product.ImagePath))
            {
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", product.ImagePath.TrimStart('/'));
                if (System.IO.File.Exists(filePath))
                    System.IO.File.Delete(filePath);
            }

            _db.Products.Remove(product);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public IActionResult ByCategory(int id)
        {
            var products = _db.Products
                .Include(p => p.Category)
                .Where(p => p.CategoryId == id)
                .ToList();

            var category = _db.Categories.FirstOrDefault(c => c.Id == id);
            ViewBag.CategoryName = category?.Name;

            return View("Index", products);
        }

        // GET: Tìm kiếm sản phẩm
        public IActionResult Search(string searchTerm)
        {
            if (string.IsNullOrEmpty(searchTerm))
            {
                return RedirectToAction("Index");
            }

            var products = _db.Products
                .Include(p => p.Category)
                .Where(p => p.Name.Contains(searchTerm) || 
                           p.Description.Contains(searchTerm) ||
                           p.Category.Name.Contains(searchTerm))
                .ToList();

            ViewBag.SearchTerm = searchTerm;
            ViewBag.SearchResults = products.Count;
            
            return View("Index", products);
        }

    }
}
