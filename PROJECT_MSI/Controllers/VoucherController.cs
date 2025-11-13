using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CosplayRentalWeb.Data;
using PROJECT_MSI.Models;

namespace PROJECT_MSI.Controllers
{
    [Authorize(Roles = "Admin")]
    public class VoucherController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public VoucherController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Voucher
        public async Task<IActionResult> Index(string keyword)
        {
            IQueryable<Voucher> query = _context.Vouchers
                .Include(v => v.CreatedByUser)
                .OrderByDescending(v => v.CreatedAt);

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(v => v.Code.Contains(keyword) || 
                                         v.Name.Contains(keyword));
            }

            var vouchers = await query.ToListAsync();
            return View(vouchers);
        }

        // GET: Voucher/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var voucher = await _context.Vouchers
                .Include(v => v.CreatedByUser)
                .FirstOrDefaultAsync(m => m.Id == id);
            
            if (voucher == null)
                return NotFound();

            // Đếm số user đã nhận voucher
            var receivedCount = await _context.UserVouchers
                .CountAsync(uv => uv.VoucherId == id);
            ViewBag.ReceivedCount = receivedCount;

            // Đếm số user đã sử dụng voucher
            var usedCount = await _context.UserVouchers
                .CountAsync(uv => uv.VoucherId == id && uv.IsUsed);
            ViewBag.UsedCount = usedCount;

            return View(voucher);
        }

        // GET: Voucher/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Voucher/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Code,Name,Description,DiscountType,DiscountValue,MaxDiscountAmount,MinOrderAmount,IsPermanent,ValidFrom,ValidTo,Quantity")] Voucher voucher)
        {
            // Kiểm tra mã voucher trùng
            if (await _context.Vouchers.AnyAsync(v => v.Code == voucher.Code))
            {
                ModelState.AddModelError("Code", "Mã voucher đã tồn tại!");
            }

            // Validate dates
            if (!voucher.IsPermanent)
            {
                if (!voucher.ValidFrom.HasValue || !voucher.ValidTo.HasValue)
                {
                    ModelState.AddModelError("", "Vui lòng nhập ngày bắt đầu và ngày kết thúc cho voucher có hạn sử dụng!");
                }
                else if (voucher.ValidTo.Value <= voucher.ValidFrom.Value)
                {
                    ModelState.AddModelError("ValidTo", "Ngày kết thúc phải sau ngày bắt đầu!");
                }
            }

            if (ModelState.IsValid)
            {
                var currentUser = await _userManager.GetUserAsync(User);
                voucher.CreatedBy = currentUser?.Id;
                voucher.CreatedAt = DateTime.Now;
                voucher.IsActive = true;
                voucher.UsedCount = 0;

                _context.Add(voucher);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Đã tạo voucher thành công!";
                return RedirectToAction(nameof(Index));
            }
            return View(voucher);
        }

        // GET: Voucher/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var voucher = await _context.Vouchers.FindAsync(id);
            if (voucher == null)
                return NotFound();

            return View(voucher);
        }

        // POST: Voucher/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Code,Name,Description,DiscountType,DiscountValue,MaxDiscountAmount,MinOrderAmount,IsPermanent,ValidFrom,ValidTo,Quantity,IsActive,CreatedBy,CreatedAt")] Voucher voucher)
        {
            if (id != voucher.Id)
                return NotFound();

            // Kiểm tra mã voucher trùng (trừ chính nó)
            if (await _context.Vouchers.AnyAsync(v => v.Code == voucher.Code && v.Id != id))
            {
                ModelState.AddModelError("Code", "Mã voucher đã tồn tại!");
            }

            // Validate dates
            if (!voucher.IsPermanent)
            {
                if (!voucher.ValidFrom.HasValue || !voucher.ValidTo.HasValue)
                {
                    ModelState.AddModelError("", "Vui lòng nhập ngày bắt đầu và ngày kết thúc cho voucher có hạn sử dụng!");
                }
                else if (voucher.ValidTo.Value <= voucher.ValidFrom.Value)
                {
                    ModelState.AddModelError("ValidTo", "Ngày kết thúc phải sau ngày bắt đầu!");
                }
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(voucher);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Đã cập nhật voucher thành công!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VoucherExists(voucher.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(voucher);
        }

        // GET: Voucher/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var voucher = await _context.Vouchers
                .Include(v => v.CreatedByUser)
                .FirstOrDefaultAsync(m => m.Id == id);
            
            if (voucher == null)
                return NotFound();

            // Đếm số user đã nhận voucher
            var receivedCount = await _context.UserVouchers
                .CountAsync(uv => uv.VoucherId == id);
            ViewBag.ReceivedCount = receivedCount;

            return View(voucher);
        }

        // POST: Voucher/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var voucher = await _context.Vouchers.FindAsync(id);
            if (voucher != null)
            {
                // Kiểm tra xem có user nào đã nhận voucher này không
                var receivedCount = await _context.UserVouchers
                    .CountAsync(uv => uv.VoucherId == id);
                
                if (receivedCount > 0)
                {
                    TempData["ErrorMessage"] = "Không thể xóa voucher này vì đã có người dùng nhận!";
                    return RedirectToAction(nameof(Delete), new { id });
                }

                _context.Vouchers.Remove(voucher);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Đã xóa voucher thành công!";
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Voucher/SendToUser/5
        public async Task<IActionResult> SendToUser(int? id)
        {
            if (id == null)
                return NotFound();

            var voucher = await _context.Vouchers.FindAsync(id);
            if (voucher == null)
                return NotFound();

            // Kiểm tra số lượng còn lại
            if (voucher.Quantity.HasValue && voucher.UsedCount >= voucher.Quantity.Value)
            {
                TempData["ErrorMessage"] = "Voucher đã hết số lượng!";
                return RedirectToAction(nameof(Index));
            }

            // Lấy danh sách membership ranks
            var ranks = await _context.MembershipRanks
                .OrderBy(r => r.RequiredPoints)
                .ToListAsync();

            // Lấy danh sách user với membership info
            var users = await _userManager.Users
                .Where(u => !u.IsAccountLocked)
                .OrderBy(u => u.UserName)
                .ToListAsync();

            // Load membership info cho mỗi user
            var userIds = users.Select(u => u.Id).ToList();
            var userMemberships = await _context.UserMemberships
                .Include(um => um.MembershipRank)
                .Where(um => userIds.Contains(um.UserId))
                .ToDictionaryAsync(um => um.UserId);

            // Nhóm users theo rank
            var usersByRank = new Dictionary<int, List<ApplicationUser>>();
            foreach (var rank in ranks)
            {
                usersByRank[rank.Id] = new List<ApplicationUser>();
            }
            
            foreach (var user in users)
            {
                if (userMemberships.ContainsKey(user.Id))
                {
                    var membership = userMemberships[user.Id];
                    if (usersByRank.ContainsKey(membership.MembershipRankId))
                    {
                        usersByRank[membership.MembershipRankId].Add(user);
                    }
                }
            }

            ViewBag.Voucher = voucher;
            ViewBag.Ranks = ranks;
            ViewBag.UsersByRank = usersByRank;
            ViewBag.UserMemberships = userMemberships;
            return View();
        }

        // POST: Voucher/SendToUser
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendToUser(int voucherId, List<int>? rankIds)
        {
            var voucher = await _context.Vouchers.FindAsync(voucherId);
            if (voucher == null)
                return NotFound();

            if (rankIds == null || !rankIds.Any())
            {
                HttpContext.Session.SetString("VoucherErrorMessage", "Vui lòng chọn ít nhất một rank!");
                return RedirectToAction(nameof(SendToUser), new { id = voucherId });
            }

            // Lấy tất cả users có rank được chọn và không bị lock
            var allUserIds = await _context.Users
                .Where(u => !u.IsAccountLocked)
                .Select(u => u.Id)
                .ToListAsync();
                
            var selectedUserIds = await _context.UserMemberships
                .Where(um => rankIds.Contains(um.MembershipRankId) && 
                            allUserIds.Contains(um.UserId))
                .Select(um => um.UserId)
                .Distinct()
                .ToListAsync();

            if (!selectedUserIds.Any())
            {
                HttpContext.Session.SetString("VoucherErrorMessage", "Không tìm thấy người dùng nào có rank được chọn!");
                return RedirectToAction(nameof(SendToUser), new { id = voucherId });
            }

            // Kiểm tra số lượng còn lại
            if (voucher.Quantity.HasValue)
            {
                var remainingQuantity = voucher.Quantity.Value - voucher.UsedCount;
                if (selectedUserIds.Count > remainingQuantity)
                {
                    HttpContext.Session.SetString("VoucherErrorMessage", $"Không đủ số lượng voucher! Chỉ còn {remainingQuantity} voucher nhưng có {selectedUserIds.Count} người dùng.");
                    return RedirectToAction(nameof(SendToUser), new { id = voucherId });
                }
            }

            int successCount = 0;
            foreach (var userId in selectedUserIds)
            {
                // Kiểm tra xem user đã nhận voucher này chưa
                var exists = await _context.UserVouchers
                    .AnyAsync(uv => uv.UserId == userId && uv.VoucherId == voucherId);
                
                if (!exists)
                {
                    var userVoucher = new UserVoucher
                    {
                        UserId = userId,
                        VoucherId = voucherId,
                        IsUsed = false,
                        ReceivedAt = DateTime.Now
                    };
                    _context.UserVouchers.Add(userVoucher);
                    successCount++;
                }
            }

            await _context.SaveChangesAsync();
            HttpContext.Session.SetString("VoucherSuccessMessage", $"Đã gửi voucher cho {successCount} người dùng!");
            return RedirectToAction(nameof(Details), new { id = voucherId });
        }

        // GET: Voucher/ResetUserRank
        [HttpGet]
        public async Task<IActionResult> ResetUserRank(string? userId)
        {
            var users = await _userManager.Users
                .Where(u => !u.IsAccountLocked)
                .OrderBy(u => u.UserName)
                .ToListAsync();

            ViewBag.Users = users;

            if (!string.IsNullOrEmpty(userId))
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user != null)
                {
                    var userMembership = await _context.UserMemberships
                        .Include(um => um.MembershipRank)
                        .FirstOrDefaultAsync(um => um.UserId == userId);
                    
                    ViewBag.SelectedUser = user;
                    ViewBag.UserMembership = userMembership;

                    // Lấy rank thấp nhất (đồng)
                    var lowestRank = await _context.MembershipRanks
                        .OrderBy(r => r.RequiredPoints)
                        .FirstOrDefaultAsync();
                    ViewBag.LowestRank = lowestRank;
                }
            }

            return View();
        }

        // POST: Voucher/ResetUserRank
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("ResetUserRank")]
        public async Task<IActionResult> ResetUserRankPost(string userId)
        {
            if (string.IsNullOrEmpty(userId))
                return BadRequest();

            var userMembership = await _context.UserMemberships
                .FirstOrDefaultAsync(um => um.UserId == userId);

            // Lấy rank thấp nhất (đồng)
            var lowestRank = await _context.MembershipRanks
                .OrderBy(r => r.RequiredPoints)
                .FirstOrDefaultAsync();

            if (lowestRank == null)
            {
                TempData["ErrorMessage"] = "Chưa có rank nào trong hệ thống!";
                return RedirectToAction(nameof(ResetUserRank));
            }

            if (userMembership == null)
            {
                // Tạo mới user membership với rank thấp nhất
                userMembership = new UserMembership
                {
                    UserId = userId,
                    MembershipRankId = lowestRank.Id,
                    Points = 0,
                    AchievedAt = DateTime.Now
                };
                _context.UserMemberships.Add(userMembership);
            }
            else
            {
                // Reset về rank thấp nhất và điểm về 0
                userMembership.MembershipRankId = lowestRank.Id;
                userMembership.Points = 0;
                userMembership.LastResetAt = DateTime.Now;
                userMembership.UpdatedAt = DateTime.Now;
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Đã reset rank thành công!";
            return RedirectToAction(nameof(ResetUserRank), new { userId });
        }

        private bool VoucherExists(int id)
        {
            return _context.Vouchers.Any(e => e.Id == id);
        }
    }
}

