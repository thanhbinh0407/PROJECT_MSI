using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CosplayRentalWeb.Data;
using PROJECT_MSI.Models;

namespace PROJECT_MSI.Controllers
{
    [Authorize]
    public class UserVoucherController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public UserVoucherController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: UserVoucher - Kho voucher của user
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            var userVouchers = await _context.UserVouchers
                .Include(uv => uv.Voucher)
                .Where(uv => uv.UserId == user.Id)
                .OrderByDescending(uv => uv.ReceivedAt)
                .ToListAsync();

            // Lọc voucher còn hiệu lực
            var now = DateTime.Now;
            var validVouchers = userVouchers.Where(uv => 
                !uv.IsUsed && 
                uv.Voucher != null && 
                uv.Voucher.IsActive &&
                (uv.Voucher.IsPermanent || 
                 (uv.Voucher.ValidFrom.HasValue && uv.Voucher.ValidTo.HasValue && 
                  now >= uv.Voucher.ValidFrom.Value && now <= uv.Voucher.ValidTo.Value))
            ).ToList();

            var expiredVouchers = userVouchers.Where(uv => 
                uv.IsUsed || 
                (uv.Voucher != null && !uv.Voucher.IsPermanent && 
                 uv.Voucher.ValidTo.HasValue && now > uv.Voucher.ValidTo.Value)
            ).ToList();

            ViewBag.ValidVouchers = validVouchers;
            ViewBag.ExpiredVouchers = expiredVouchers;

            return View(userVouchers);
        }

        // GET: UserVoucher/MyMembership - Xem thông tin rank của user
        public async Task<IActionResult> MyMembership()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            var userMembership = await _context.UserMemberships
                .Include(um => um.MembershipRank)
                .FirstOrDefaultAsync(um => um.UserId == user.Id);

            // Lấy tất cả ranks để hiển thị
            var allRanks = await _context.MembershipRanks
                .OrderBy(r => r.RequiredPoints)
                .ToListAsync();

            // Tính điểm cần thiết để đạt rank tiếp theo
            MembershipRank? nextRank = null;
            int? pointsNeeded = null;

            if (userMembership != null && userMembership.MembershipRank != null)
            {
                nextRank = allRanks
                    .FirstOrDefault(r => r.RequiredPoints > userMembership.MembershipRank.RequiredPoints);
                
                if (nextRank != null)
                {
                    pointsNeeded = nextRank.RequiredPoints - userMembership.Points;
                }
            }
            else if (allRanks.Any())
            {
                // User chưa có rank, lấy rank đầu tiên
                nextRank = allRanks.First();
                pointsNeeded = nextRank.RequiredPoints;
            }

            ViewBag.UserMembership = userMembership;
            ViewBag.AllRanks = allRanks;
            ViewBag.NextRank = nextRank;
            ViewBag.PointsNeeded = pointsNeeded;

            return View(userMembership);
        }
    }
}


