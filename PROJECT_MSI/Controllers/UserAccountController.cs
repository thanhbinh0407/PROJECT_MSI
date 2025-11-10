using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PROJECT_MSI.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace PROJECT_MSI.Controllers
{
    [AllowAnonymous]
    public class UserAccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UserAccountController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        // GET: UserAccount/LockStatus
        public async Task<IActionResult> LockStatus(string userId)
        {
            ApplicationUser user = null;

            if (!string.IsNullOrEmpty(userId))
            {
                user = await _userManager.FindByIdAsync(userId);
            }
            else if (User.Identity.IsAuthenticated)
            {
                user = await _userManager.GetUserAsync(User);
            }

            if (user == null)
                return NotFound();

            if (!user.IsAccountLocked)
            {
                return RedirectToAction("Index", "Home");
            }

            return View(user);
        }

        // POST: UserAccount/SubmitFeedback
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitFeedback(string userId, string feedback)
        {
            if (string.IsNullOrEmpty(userId))
            {
                TempData["ErrorMessage"] = "Không tìm thấy thông tin người dùng.";
                return RedirectToAction("Index", "Home");
            }

            if (string.IsNullOrWhiteSpace(feedback))
            {
                TempData["ErrorMessage"] = "Vui lòng nhập phản hồi của bạn.";
                return RedirectToAction(nameof(LockStatus), new { userId = userId });
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy tài khoản người dùng.";
                return RedirectToAction("Index", "Home");
            }

            if (!user.IsAccountLocked)
            {
                return RedirectToAction("Index", "Home");
            }

            try
            {
                user.UserFeedback = feedback;
                user.FeedbackSubmittedAt = DateTime.Now;
                user.FeedbackReviewed = false;

                var result = await _userManager.UpdateAsync(user);
                if (result.Succeeded)
                {
                    TempData["SuccessMessage"] = "Phản hồi của bạn đã được gửi thành công. Quản trị viên sẽ xem xét và phản hồi sớm nhất có thể.";
                }
                else
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    TempData["ErrorMessage"] = $"Có lỗi xảy ra khi gửi phản hồi: {errors}";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Có lỗi xảy ra: {ex.Message}";
            }

            return RedirectToAction(nameof(LockStatus), new { userId = userId });
        }
    }
}
