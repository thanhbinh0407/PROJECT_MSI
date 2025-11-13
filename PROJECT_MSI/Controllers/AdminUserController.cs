using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CosplayRentalWeb.Data;
using PROJECT_MSI.Models;

namespace PROJECT_MSI.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminUserController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminUserController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: AdminUser - Danh sách tất cả người dùng
        public async Task<IActionResult> Index(string keyword)
        {
            IQueryable<ApplicationUser> query = _userManager.Users;

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(u => u.UserName.Contains(keyword) || 
                                         u.Email.Contains(keyword) || 
                                         (u.FullName != null && u.FullName.Contains(keyword)));
            }

            var users = await query.OrderByDescending(u => u.CreatedAt).ToListAsync();
            
            // Get roles for each user
            var userRoles = new Dictionary<string, IList<string>>();
            foreach (var user in users)
            {
                userRoles[user.Id] = await _userManager.GetRolesAsync(user);
            }
            ViewBag.UserRoles = userRoles;

            return View(users);
        }

        // GET: AdminUser/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return NotFound();

            var roles = await _userManager.GetRolesAsync(user);
            ViewBag.UserRoles = roles;

            // Get orders count
            var ordersCount = await _context.RentalOrders.CountAsync(o => o.UserId == id);
            ViewBag.OrdersCount = ordersCount;

            // Get locked by admin info if exists
            if (!string.IsNullOrEmpty(user.LockedByAdminId))
            {
                var lockedByAdmin = await _userManager.FindByIdAsync(user.LockedByAdminId);
                ViewBag.LockedByAdmin = lockedByAdmin?.FullName ?? lockedByAdmin?.UserName ?? "Unknown";
            }

            return View(user);
        }

        // POST: AdminUser/Lock
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Lock(string userId, string lockReason)
        {
            if (string.IsNullOrEmpty(userId))
                return BadRequest();

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return NotFound();

            var currentAdmin = await _userManager.GetUserAsync(User);
            if (currentAdmin == null)
                return Unauthorized();

            user.IsAccountLocked = true;
            user.LockReason = lockReason;
            user.LockedAt = DateTime.Now;
            user.LockedByAdminId = currentAdmin.Id;

            var result = await _userManager.UpdateAsync(user);
            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = $"Đã khóa tài khoản của {user.UserName}";
            }
            else
            {
                TempData["ErrorMessage"] = "Có lỗi xảy ra khi khóa tài khoản";
            }

            return RedirectToAction(nameof(Details), new { id = userId });
        }

        // POST: AdminUser/Unlock
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Unlock(string userId)
        {
            if (string.IsNullOrEmpty(userId))
                return BadRequest();

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return NotFound();

            user.IsAccountLocked = false;
            user.LockReason = null;
            user.LockedAt = null;
            user.LockedByAdminId = null;
            user.UserFeedback = null;
            user.FeedbackSubmittedAt = null;
            user.FeedbackReviewed = false;

            var result = await _userManager.UpdateAsync(user);
            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = $"Đã mở khóa tài khoản của {user.UserName}";
            }
            else
            {
                TempData["ErrorMessage"] = "Có lỗi xảy ra khi mở khóa tài khoản";
            }

            return RedirectToAction(nameof(Details), new { id = userId });
        }

        // GET: AdminUser/ViewFeedback
        public async Task<IActionResult> ViewFeedback(string userId)
        {
            if (string.IsNullOrEmpty(userId))
                return NotFound();

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return NotFound();

            return View(user);
        }

        // POST: AdminUser/MarkFeedbackReviewed
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkFeedbackReviewed(string userId)
        {
            if (string.IsNullOrEmpty(userId))
                return BadRequest();

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return NotFound();

            user.FeedbackReviewed = true;
            await _userManager.UpdateAsync(user);

            TempData["SuccessMessage"] = "Đã đánh dấu phản hồi đã xem";
            return RedirectToAction(nameof(ViewFeedback), new { id = userId });
        }
    }
}
