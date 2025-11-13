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
                        .ThenInclude(i => i.User)
                .Include(p => p.ProductImages)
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
        public async Task<IActionResult> Create([Bind("Name,PricePerDay,Description,QuantityAvailable,Status,CategoryId")] Product product, IFormFile? primaryImageFile)
        {
            // Lấy các file bổ sung từ Request.Form.Files
            var additionalImageFiles = Request.Form.Files
                .Where(f => f.Name == "additionalImageFiles" && f.Length > 0)
                .ToList();

            // Debug: Log thông tin
            Console.WriteLine($"Product Name: {product?.Name}");
            Console.WriteLine($"Product CategoryId: {product?.CategoryId}");
            Console.WriteLine($"PrimaryImageFile: {(primaryImageFile != null ? primaryImageFile.FileName : "null")}");
            Console.WriteLine($"ModelState.IsValid (before image check): {ModelState.IsValid}");
            
            // Kiểm tra ảnh đại diện
            if (primaryImageFile == null || primaryImageFile.Length == 0)
            {
                ModelState.AddModelError("primaryImageFile", "Vui lòng chọn ảnh đại diện cho sản phẩm.");
            }
            else if (primaryImageFile.Length > 100 * 1024 * 1024)
            {
                ModelState.AddModelError("primaryImageFile", "Ảnh đại diện không được lớn hơn 100MB.");
            }
            else
            {
                // Validate file extension
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
                var fileExtension = Path.GetExtension(primaryImageFile.FileName).ToLowerInvariant();
                if (!allowedExtensions.Contains(fileExtension))
                {
                    ModelState.AddModelError("primaryImageFile", "Chỉ chấp nhận file .jpg, .jpeg, .png");
                }
            }

            // Debug: Log ModelState errors
            if (!ModelState.IsValid)
            {
                Console.WriteLine("ModelState Errors:");
                foreach (var error in ModelState)
                {
                    if (error.Value.Errors.Count > 0)
                    {
                        Console.WriteLine($"  {error.Key}: {string.Join(", ", error.Value.Errors.Select(e => e.ErrorMessage))}");
                    }
                }
            }

            if (ModelState.IsValid)
            {
                try
                {
                    string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                    Directory.CreateDirectory(uploadsFolder);

                    // Xử lý ảnh đại diện
                    if (primaryImageFile != null && primaryImageFile.Length > 0)
                    {
                        string fileName = Guid.NewGuid() + Path.GetExtension(primaryImageFile.FileName);
                        string filePath = Path.Combine(uploadsFolder, fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await primaryImageFile.CopyToAsync(stream);
                        }

                        product.ImagePath = "/uploads/" + fileName;
                    }

                    Console.WriteLine($"Saving product: Name={product.Name}, CategoryId={product.CategoryId}, ImagePath={product.ImagePath}");
                    
                    _db.Add(product);
                    await _db.SaveChangesAsync();
                    
                    Console.WriteLine($"Product saved with Id: {product.Id}");

                    // Xử lý ảnh đại diện vào ProductImages
                    if (primaryImageFile != null && primaryImageFile.Length > 0 && !string.IsNullOrEmpty(product.ImagePath))
                    {
                        var primaryImage = new ProductImage
                        {
                            ProductId = product.Id,
                            ImagePath = product.ImagePath,
                            IsPrimary = true,
                            DisplayOrder = 0
                        };
                        _db.ProductImages.Add(primaryImage);
                    }

                    // Xử lý các ảnh bổ sung
                    if (additionalImageFiles != null && additionalImageFiles.Any())
                    {
                        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
                        int displayOrder = 1;
                        foreach (var file in additionalImageFiles)
                        {
                            if (file != null && file.Length > 0)
                            {
                                var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
                                if (file.Length <= 100 * 1024 * 1024 && allowedExtensions.Contains(fileExtension))
                                {
                                    string fileName = Guid.NewGuid() + fileExtension;
                                    string filePath = Path.Combine(uploadsFolder, fileName);

                                    using (var stream = new FileStream(filePath, FileMode.Create))
                                    {
                                        await file.CopyToAsync(stream);
                                    }

                                    var productImage = new ProductImage
                                    {
                                        ProductId = product.Id,
                                        ImagePath = "/uploads/" + fileName,
                                        IsPrimary = false,
                                        DisplayOrder = displayOrder++
                                    };
                                    _db.ProductImages.Add(productImage);
                                }
                            }
                        }
                    }

                    await _db.SaveChangesAsync();
                    Console.WriteLine("Product and images saved successfully!");
                    TempData["SuccessMessage"] = "Đã tạo sản phẩm thành công!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error saving product: {ex.Message}");
                    Console.WriteLine($"Stack trace: {ex.StackTrace}");
                    ModelState.AddModelError("", $"Có lỗi xảy ra khi lưu sản phẩm: {ex.Message}");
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
            var product = _db.Products
                .Include(p => p.ProductImages)
                .FirstOrDefault(p => p.Id == id);
            if (product == null)
                return NotFound();

            ViewBag.Categories = _db.Categories.ToList();
            return View(product);
        }

        // POST: Xử lý chỉnh sửa sản phẩm
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, Product product, IFormFile? primaryImageFile, int[]? deleteImageIds)
        {
            if (id != product.Id)
                return BadRequest();

            if (ModelState.IsValid)
            {
                var existingProduct = _db.Products
                    .Include(p => p.ProductImages)
                    .FirstOrDefault(p => p.Id == id);
                if (existingProduct == null)
                    return NotFound();

                existingProduct.Name = product.Name;
                existingProduct.PricePerDay = product.PricePerDay;
                existingProduct.Description = product.Description;
                existingProduct.QuantityAvailable = product.QuantityAvailable;
                existingProduct.Status = product.Status;
                existingProduct.CategoryId = product.CategoryId;

                string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                Directory.CreateDirectory(uploadsFolder);

                // Xử lý xóa ảnh
                if (deleteImageIds != null && deleteImageIds.Length > 0)
                {
                    var imagesToDelete = existingProduct.ProductImages?
                        .Where(img => deleteImageIds.Contains(img.Id))
                        .ToList() ?? new List<ProductImage>();
                    
                    foreach (var img in imagesToDelete)
                    {
                        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", img.ImagePath.TrimStart('/'));
                        if (System.IO.File.Exists(filePath))
                            System.IO.File.Delete(filePath);
                        
                        _db.ProductImages.Remove(img);
                    }
                }

                // Xử lý ảnh đại diện mới
                if (primaryImageFile != null && primaryImageFile.Length > 0)
                {
                    if (primaryImageFile.Length > 100 * 1024 * 1024)
                    {
                        ModelState.AddModelError("primaryImageFile", "Ảnh đại diện không được lớn hơn 100MB.");
                    }
                    else
                    {
                        // Xóa ảnh đại diện cũ nếu có
                        var oldPrimaryImage = existingProduct.ProductImages?.FirstOrDefault(img => img.IsPrimary);
                        if (oldPrimaryImage != null)
                        {
                            var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", oldPrimaryImage.ImagePath.TrimStart('/'));
                            if (System.IO.File.Exists(oldFilePath))
                                System.IO.File.Delete(oldFilePath);
                            _db.ProductImages.Remove(oldPrimaryImage);
                        }

                        string fileName = Guid.NewGuid() + Path.GetExtension(primaryImageFile.FileName);
                        string filePath = Path.Combine(uploadsFolder, fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await primaryImageFile.CopyToAsync(stream);
                        }

                        existingProduct.ImagePath = "/uploads/" + fileName;
                        
                        var newPrimaryImage = new ProductImage
                        {
                            ProductId = existingProduct.Id,
                            ImagePath = existingProduct.ImagePath,
                            IsPrimary = true,
                            DisplayOrder = 0
                        };
                        _db.ProductImages.Add(newPrimaryImage);
                    }
                }

                // Xử lý các ảnh bổ sung mới - lấy từ Request.Form.Files
                var additionalImageFiles = Request.Form.Files
                    .Where(f => f.Name == "additionalImageFiles" && f.Length > 0)
                    .ToList();

                if (additionalImageFiles != null && additionalImageFiles.Any())
                {
                    var existingImages = existingProduct.ProductImages?.Where(img => !img.IsPrimary).ToList() ?? new List<ProductImage>();
                    int maxDisplayOrder = existingImages.Any() ? existingImages.Max(img => img.DisplayOrder) : 0;
                    int displayOrder = maxDisplayOrder + 1;

                    foreach (var file in additionalImageFiles)
                    {
                        if (file != null && file.Length > 0 && file.Length <= 100 * 1024 * 1024)
                        {
                            string fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
                            string filePath = Path.Combine(uploadsFolder, fileName);

                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                await file.CopyToAsync(stream);
                            }

                            var productImage = new ProductImage
                            {
                                ProductId = existingProduct.Id,
                                ImagePath = "/uploads/" + fileName,
                                IsPrimary = false,
                                DisplayOrder = displayOrder++
                            };
                            _db.ProductImages.Add(productImage);
                        }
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

            // Kiểm tra xem có đơn hàng nào đang sử dụng sản phẩm này không
            var hasOrders = await _db.RentalOrders.AnyAsync(o => o.ProductId == id);
            if (hasOrders)
            {
                // Lấy tất cả RentalOrder liên quan đến sản phẩm này
                var rentalOrderIds = await _db.RentalOrders
                    .Where(o => o.ProductId == id)
                    .Select(o => o.Id)
                    .ToListAsync();

                // Set RentalOrderId = null trong UserVouchers trước khi xóa RentalOrders
                var userVouchers = await _db.UserVouchers
                    .Where(uv => uv.RentalOrderId != null && rentalOrderIds.Contains(uv.RentalOrderId.Value))
                    .ToListAsync();

                foreach (var userVoucher in userVouchers)
                {
                    userVoucher.RentalOrderId = null;
                }

                await _db.SaveChangesAsync();
            }

            // Xóa tất cả ReviewInteractions liên quan đến các Review của sản phẩm này
            var reviewIds = await _db.Reviews
                .Where(r => r.ProductId == id)
                .Select(r => r.Id)
                .ToListAsync();

            if (reviewIds.Any())
            {
                var reviewInteractions = await _db.ReviewInteractions
                    .Where(ri => reviewIds.Contains(ri.ReviewId))
                    .ToListAsync();

                _db.ReviewInteractions.RemoveRange(reviewInteractions);
                await _db.SaveChangesAsync();
            }

            // Xóa ảnh sản phẩm
            if (!string.IsNullOrEmpty(product.ImagePath))
            {
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", product.ImagePath.TrimStart('/'));
                if (System.IO.File.Exists(filePath))
                    System.IO.File.Delete(filePath);
            }

            // Xóa sản phẩm (sẽ cascade xóa các RentalOrder và Reviews liên quan)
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
