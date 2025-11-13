using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CosplayRentalWeb.Data;
using PROJECT_MSI.Models;

namespace PROJECT_MSI.Controllers
{
    [Authorize(Roles = "Admin")]
    public class MembershipRankController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MembershipRankController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: MembershipRank
        public async Task<IActionResult> Index()
        {
            var ranks = await _context.MembershipRanks
                .OrderBy(r => r.RequiredPoints)
                .ToListAsync();
            return View(ranks);
        }

        // GET: MembershipRank/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var membershipRank = await _context.MembershipRanks
                .FirstOrDefaultAsync(m => m.Id == id);
            
            if (membershipRank == null)
                return NotFound();

            // Đếm số user có rank này
            var userCount = await _context.UserMemberships
                .CountAsync(um => um.MembershipRankId == id);
            ViewBag.UserCount = userCount;

            return View(membershipRank);
        }

        // GET: MembershipRank/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: MembershipRank/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,RequiredPoints,DiscountPercentage,Description,BadgeColor")] MembershipRank membershipRank)
        {
            if (ModelState.IsValid)
            {
                membershipRank.CreatedAt = DateTime.Now;
                _context.Add(membershipRank);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Đã tạo rank thành công!";
                return RedirectToAction(nameof(Index));
            }
            return View(membershipRank);
        }

        // GET: MembershipRank/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var membershipRank = await _context.MembershipRanks.FindAsync(id);
            if (membershipRank == null)
                return NotFound();

            return View(membershipRank);
        }

        // POST: MembershipRank/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,RequiredPoints,DiscountPercentage,Description,BadgeColor,CreatedAt")] MembershipRank membershipRank)
        {
            if (id != membershipRank.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    membershipRank.UpdatedAt = DateTime.Now;
                    _context.Update(membershipRank);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Đã cập nhật rank thành công!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MembershipRankExists(membershipRank.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(membershipRank);
        }

        // GET: MembershipRank/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var membershipRank = await _context.MembershipRanks
                .FirstOrDefaultAsync(m => m.Id == id);
            
            if (membershipRank == null)
                return NotFound();

            // Kiểm tra xem có user nào đang sử dụng rank này không
            var userCount = await _context.UserMemberships
                .CountAsync(um => um.MembershipRankId == id);
            ViewBag.UserCount = userCount;

            return View(membershipRank);
        }

        // POST: MembershipRank/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var membershipRank = await _context.MembershipRanks.FindAsync(id);
            if (membershipRank != null)
            {
                // Kiểm tra xem có user nào đang sử dụng rank này không
                var userCount = await _context.UserMemberships
                    .CountAsync(um => um.MembershipRankId == id);
                
                if (userCount > 0)
                {
                    TempData["ErrorMessage"] = "Không thể xóa rank này vì đang có người dùng sử dụng!";
                    return RedirectToAction(nameof(Delete), new { id });
                }

                _context.MembershipRanks.Remove(membershipRank);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Đã xóa rank thành công!";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool MembershipRankExists(int id)
        {
            return _context.MembershipRanks.Any(e => e.Id == id);
        }
    }
}

