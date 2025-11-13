using CosplayRentalWeb.Data; // Sử dụng namespace bạn cung cấp
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PROJECT_MSI.Models;
using System.Threading.Tasks;

namespace PROJECT_MSI.Controllers
{
    [Authorize]
    public class ReviewController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ReviewController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int productId, int rating, string comment)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest("Dữ liệu không hợp lệ.");
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized("Không thể xác định người dùng.");
            }

            var product = await _context.Products.FindAsync(productId);
            if (product == null)
            {
                return NotFound("Sản phẩm không tồn tại.");
            }

            var review = new Review
            {
                ProductId = productId,
                UserId = user.Id,
                Rating = rating,
                Comment = comment,
                CreatedAt = DateTime.Now
            };

            _context.Reviews.Add(review);

            try
            {
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Đánh giá của bạn đã được gửi thành công!";
            }
            catch (Exception)
            {
                return StatusCode(500, "Có lỗi xảy ra khi lưu đánh giá. Vui lòng thử lại.");
            }

            return RedirectToAction("Details", "Product", new { id = productId });
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> Interact(int reviewId, string action)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
            {
                return Json(new { success = false, message = "Vui lòng đăng nhập để tương tác." });
            }

            // Chuẩn hóa action (Like hoặc Dislike với chữ hoa đầu)
            action = action?.Trim();
            if (string.IsNullOrEmpty(action) || (action.ToLower() != "like" && action.ToLower() != "dislike"))
            {
                return Json(new { success = false, message = "Hành động không hợp lệ." });
            }
            action = char.ToUpper(action[0]) + action.Substring(1).ToLower(); // "Like" hoặc "Dislike"

            var review = await _context.Reviews
                .Include(r => r.Interactions)
                .FirstOrDefaultAsync(r => r.Id == reviewId);

            if (review == null)
            {
                return Json(new { success = false, message = "Đánh giá không tồn tại." });
            }

            var existingInteraction = review.Interactions
                .FirstOrDefault(i => i.UserId == userId);

            if (existingInteraction != null)
            {
                if (existingInteraction.Action == action)
                {
                    // Nếu đã tương tác cùng loại, hủy tương tác
                    if (existingInteraction.Action == "Like") review.Likes--;
                    else if (existingInteraction.Action == "Dislike") review.Dislikes--;
                    _context.ReviewInteractions.Remove(existingInteraction);
                }
                else
                {
                    // Nếu đã tương tác loại khác, đổi sang loại mới
                    if (existingInteraction.Action == "Like") review.Likes--;
                    else if (existingInteraction.Action == "Dislike") review.Dislikes--;
                    
                    existingInteraction.Action = action;
                    existingInteraction.InteractedAt = DateTime.Now;
                    
                    if (action == "Like") review.Likes++;
                    else if (action == "Dislike") review.Dislikes++;
                }
            }
            else
            {
                // Thêm tương tác mới
                var interaction = new ReviewInteraction
                {
                    ReviewId = reviewId,
                    UserId = userId,
                    Action = action,
                    InteractedAt = DateTime.Now
                };
                _context.ReviewInteractions.Add(interaction);

                // Cập nhật số lượng
                if (action == "Like") review.Likes++;
                else if (action == "Dislike") review.Dislikes++;
            }

            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                count = action == "Like" ? review.Likes : review.Dislikes,
                otherCount = action == "Like" ? review.Dislikes : review.Likes
            });
        }
    }
}