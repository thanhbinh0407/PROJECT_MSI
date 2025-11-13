using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PROJECT_MSI.Models;
using CosplayRentalWeb.Data;

namespace PROJECT_MSI.Controllers
{
    [Authorize]
    public class ChatController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ChatController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Chat/Index
        public async Task<IActionResult> Index()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return Unauthorized();

            // Cache admin ID in session
            var adminId = HttpContext.Session.GetString("AdminUserId");
            ApplicationUser? admin = null;
            
            if (string.IsNullOrEmpty(adminId))
            {
                var adminUsers = await _userManager.GetUsersInRoleAsync("Admin");
                admin = adminUsers.FirstOrDefault();
                if (admin == null)
                {
                    ViewBag.ErrorMessage = "Không tìm thấy admin trong hệ thống";
                    return View();
                }
                adminId = admin.Id;
                HttpContext.Session.SetString("AdminUserId", adminId);
            }
            else
            {
                admin = await _userManager.FindByIdAsync(adminId);
                if (admin == null)
                {
                    // Cache invalid, refresh
                    HttpContext.Session.Remove("AdminUserId");
                    var adminUsers = await _userManager.GetUsersInRoleAsync("Admin");
                    admin = adminUsers.FirstOrDefault();
                    if (admin == null)
                    {
                        ViewBag.ErrorMessage = "Không tìm thấy admin trong hệ thống";
                        return View();
                    }
                    adminId = admin.Id;
                    HttpContext.Session.SetString("AdminUserId", adminId);
                }
            }

            // Optimized query - no Include needed for display
            var messages = await _context.ChatMessages
                .Where(m => (m.SenderId == currentUser.Id && m.ReceiverId == adminId) ||
                           (m.SenderId == adminId && m.ReceiverId == currentUser.Id))
                .OrderBy(m => m.SentAt)
                .ToListAsync();

            // Đánh dấu tin nhắn chưa đọc là đã đọc
            var unreadMessages = messages.Where(m => !m.IsRead && m.ReceiverId == currentUser.Id).ToList();
            if (unreadMessages.Any())
            {
                foreach (var msg in unreadMessages)
                {
                    msg.IsRead = true;
                }
                await _context.SaveChangesAsync();
            }

            ViewBag.Admin = admin;
            ViewBag.Messages = messages;
            ViewBag.AdminId = adminId; // Pass admin ID for AJAX calls
            return View();
        }

        // GET: Chat/GetMessages - API endpoint for widget (optimized - no Include needed)
        [HttpGet]
        public async Task<IActionResult> GetMessages()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return Unauthorized();

            // Cache admin ID in session to avoid repeated queries
            var adminId = HttpContext.Session.GetString("AdminUserId");
            if (string.IsNullOrEmpty(adminId))
            {
                var adminUsers = await _userManager.GetUsersInRoleAsync("Admin");
                var admin = adminUsers.FirstOrDefault();
                if (admin == null)
                {
                    return Json(new { success = false, messages = new List<object>() });
                }
                adminId = admin.Id;
                HttpContext.Session.SetString("AdminUserId", adminId);
            }

            // Optimized query - no Include needed since we only select specific fields
            var messages = await _context.ChatMessages
                .Where(m => (m.SenderId == currentUser.Id && m.ReceiverId == adminId) ||
                           (m.SenderId == adminId && m.ReceiverId == currentUser.Id))
                .OrderBy(m => m.SentAt)
                .Select(m => new
                {
                    id = m.Id,
                    message = m.Message,
                    sentAt = m.SentAt.ToString("HH:mm dd/MM/yyyy"),
                    isSent = m.SenderId == currentUser.Id
                })
                .ToListAsync();

            return Json(new { success = true, messages = messages });
        }

        // POST: Chat/SendMessage
        [HttpPost]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> SendMessage(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                return BadRequest("Tin nhắn không được để trống");
            }

            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null) return Unauthorized();

            // Lấy admin user
            var adminUsers = await _userManager.GetUsersInRoleAsync("Admin");
            var admin = adminUsers.FirstOrDefault();
            
            if (admin == null)
            {
                return BadRequest("Không tìm thấy admin");
            }

            var chatMessage = new ChatMessage
            {
                SenderId = currentUser.Id,
                ReceiverId = admin.Id,
                Message = message,
                SentAt = DateTime.Now,
                IsRead = false
            };

            _context.ChatMessages.Add(chatMessage);
            await _context.SaveChangesAsync();

            return Ok(new { success = true });
        }

        // GET: Chat/Admin - Chỉ dành cho admin
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Admin()
        {
            var adminId = _userManager.GetUserId(User);
            
            // Lấy danh sách tất cả users đã chat với admin (cả gửi và nhận)
            var userIds = await _context.ChatMessages
                .Where(m => (m.ReceiverId == adminId) || (m.SenderId == adminId))
                .Select(m => m.SenderId == adminId ? m.ReceiverId : m.SenderId)
                .Distinct()
                .ToListAsync();

            var users = await _context.Users
                .Where(u => userIds.Contains(u.Id) && u.Id != adminId)
                .ToListAsync();

            // Lấy số tin nhắn chưa đọc cho mỗi user
            var unreadCounts = await _context.ChatMessages
                .Where(m => m.ReceiverId == adminId && !m.IsRead)
                .GroupBy(m => m.SenderId)
                .Select(g => new { UserId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.UserId, x => x.Count);

            ViewBag.Users = users;
            ViewBag.UnreadCounts = unreadCounts;
            return View();
        }

        // GET: Chat/GetAdminMessages - API endpoint for admin chat (optimized)
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAdminMessages(string userId)
        {
            var admin = await _userManager.GetUserAsync(User);
            if (admin == null) return Unauthorized();

            // Optimized query - no Include needed
            var messages = await _context.ChatMessages
                .Where(m => (m.SenderId == admin.Id && m.ReceiverId == userId) ||
                           (m.SenderId == userId && m.ReceiverId == admin.Id))
                .OrderBy(m => m.SentAt)
                .Select(m => new
                {
                    id = m.Id,
                    message = m.Message,
                    sentAt = m.SentAt.ToString("HH:mm dd/MM/yyyy"),
                    isSent = m.SenderId == admin.Id
                })
                .ToListAsync();

            return Json(new { success = true, messages = messages });
        }

        // GET: Chat/AdminChat/{userId} - Chat với user cụ thể (admin)
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AdminChat(string userId)
        {
            var admin = await _userManager.GetUserAsync(User);
            var targetUser = await _userManager.FindByIdAsync(userId);
            
            if (admin == null || targetUser == null)
            {
                return NotFound();
            }

            // Optimized query - no Include needed for display
            var messages = await _context.ChatMessages
                .Where(m => (m.SenderId == admin.Id && m.ReceiverId == userId) ||
                           (m.SenderId == userId && m.ReceiverId == admin.Id))
                .OrderBy(m => m.SentAt)
                .ToListAsync();

            // Đánh dấu tin nhắn chưa đọc là đã đọc
            var unreadMessages = messages.Where(m => !m.IsRead && m.ReceiverId == admin.Id).ToList();
            if (unreadMessages.Any())
            {
                foreach (var msg in unreadMessages)
                {
                    msg.IsRead = true;
                }
                await _context.SaveChangesAsync();
            }

            ViewBag.TargetUser = targetUser;
            ViewBag.Messages = messages;
            return View();
        }

        // POST: Chat/AdminSendMessage
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> AdminSendMessage(string userId, string message)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                return BadRequest("Tin nhắn không được để trống");
            }

            var admin = await _userManager.GetUserAsync(User);
            if (admin == null) return Unauthorized();

            var chatMessage = new ChatMessage
            {
                SenderId = admin.Id,
                ReceiverId = userId,
                Message = message,
                SentAt = DateTime.Now,
                IsRead = false
            };

            _context.ChatMessages.Add(chatMessage);
            await _context.SaveChangesAsync();

            return Ok(new { success = true });
        }
    }
}

