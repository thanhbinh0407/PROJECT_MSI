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
    public class CategoryController : Controller
    {
        private readonly ApplicationDbContext _db;

        public CategoryController(ApplicationDbContext db)
        {
            _db = db;
        }

        // GET: Hiển thị danh sách danh mục
        public IActionResult Index()
        {
            var categories = _db.Categories
                .Include(c => c.Products)
                .ToList();
            return View(categories);
        }

        // GET: Hiển thị chi tiết danh mục (kèm danh sách sản phẩm liên kết)
        public IActionResult Details(int id)
        {
            var category = _db.Categories
                              .Include(c => c.Products)
                              .FirstOrDefault(c => c.Id == id);

            if (category == null)
                return NotFound();

            return View(category);
        }

        // GET: Hiển thị form tạo danh mục
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View(new Category());
        }

        // POST: Xử lý tạo danh mục mới kèm upload ảnh
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(Category model, IFormFile? imageFile)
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

                        model.ImagePath = "/uploads/" + fileName;
                    }
                }

                if (ModelState.IsValid)
                {
                    _db.Categories.Add(model);
                    await _db.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
            }

            return View(model);
        }

        // GET: Hiển thị form chỉnh sửa danh mục
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int id)
        {
            var category = _db.Categories.FirstOrDefault(c => c.Id == id);
            if (category == null)
                return NotFound();

            return View(category);
        }

        // POST: Xử lý cập nhật danh mục
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, Category model, IFormFile? imageFile)
        {
            if (id != model.Id)
                return BadRequest();

            if (ModelState.IsValid)
            {
                var existingCategory = _db.Categories.FirstOrDefault(c => c.Id == id);
                if (existingCategory == null)
                    return NotFound();

                existingCategory.Name = model.Name;

                if (imageFile != null && imageFile.Length > 0)
                {
                    if (imageFile.Length > 2 * 1024 * 1024)
                    {
                        ModelState.AddModelError("imageFile", "Ảnh không được lớn hơn 2MB.");
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(existingCategory.ImagePath))
                        {
                            var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", existingCategory.ImagePath.TrimStart('/'));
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

                        existingCategory.ImagePath = "/uploads/" + fileName;
                    }
                }

                if (ModelState.IsValid)
                {
                    await _db.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
            }

            return View(model);
        }

        // GET: Hiển thị form xác nhận xóa danh mục
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var category = _db.Categories
                              .Include(c => c.Products)
                              .FirstOrDefault(c => c.Id == id);

            if (category == null)
                return NotFound();

            return View(category);
        }

        // POST: Xử lý xóa danh mục
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var category = _db.Categories
                              .Include(c => c.Products)
                              .FirstOrDefault(c => c.Id == id);

            if (category == null)
                return NotFound();

            if (category.Products != null && category.Products.Any())
            {
                ModelState.AddModelError("", "Không thể xóa danh mục vì vẫn còn sản phẩm liên kết.");
                return View(category);
            }

            if (!string.IsNullOrEmpty(category.ImagePath))
            {
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", category.ImagePath.TrimStart('/'));
                if (System.IO.File.Exists(filePath))
                    System.IO.File.Delete(filePath);
            }

            _db.Categories.Remove(category);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Tìm kiếm danh mục
        public IActionResult Search(string searchTerm)
        {
            if (string.IsNullOrEmpty(searchTerm))
            {
                return RedirectToAction("Index");
            }

            var categories = _db.Categories
                .Where(c => c.Name.Contains(searchTerm))
                .ToList();

            ViewBag.SearchTerm = searchTerm;
            ViewBag.SearchResults = categories.Count;
            
            return View("Index", categories);
        }
    }
}
