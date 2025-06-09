using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CosplayRentalWeb.Data;
using PROJECT_MSI.Models;

namespace PROJECT_MSI.Controllers
{
    [Authorize]
    public class RentalOrderController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public RentalOrderController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Danh sách đơn thuê của người dùng hiện tại
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var orders = await _context.RentalOrders
                .Include(o => o.Product)
                .Where(o => o.UserId == user.Id)
                .ToListAsync();
            return View(orders);
        }

        // GET: Hiển thị form tạo đơn (có danh sách sản phẩm để chọn)
        public async Task<IActionResult> Create()
        {
            ViewBag.Products = await _context.Products.ToListAsync();
            return View();
        }

        // POST: Tạo đơn thuê
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int productId, DateTime rentalDate, DateTime returnDate)
        {
            if (returnDate <= rentalDate)
            {
                ModelState.AddModelError("", "Ngày trả phải sau ngày thuê.");
                ViewBag.Products = await _context.Products.ToListAsync();
                return View();
            }

            var user = await _userManager.GetUserAsync(User);
            var product = await _context.Products.FindAsync(productId);
            if (product == null) return NotFound();

            var days = (returnDate - rentalDate).Days;
            var total = days * product.PricePerDay;

            var order = new RentalOrder
            {
                UserId = user.Id,
                ProductId = productId,
                RentalDate = rentalDate,
                ReturnDate = returnDate,
                TotalPrice = total,
                Status = "Chờ xác nhận"
            };

            _context.RentalOrders.Add(order);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // Admin: duyệt/hủy đơn
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Manage()
        {
            var orders = await _context.RentalOrders
                .Include(o => o.Product)
                .Include(o => o.User)
                .ToListAsync();
            return View(orders);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var order = await _context.RentalOrders.FindAsync(id);
            if (order == null) return NotFound();

            order.Status = status;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Manage));
        }
    }
}