using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CosplayRentalWeb.Data;
using PROJECT_MSI.Models;
using System.Security.Claims;

namespace PROJECT_MSI.Controllers
{
    [Authorize]
    public class UserProfileController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public UserProfileController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: UserProfile - Xem/Chỉnh sửa profile của chính mình
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return NotFound();

            var profile = await _context.UserProfiles
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.UserId == user.Id);

            if (profile == null)
            {
                // Tạo profile mới nếu chưa có
                profile = new UserProfile
                {
                    UserId = user.Id,
                    FullName = user.FullName ?? user.UserName,
                    ContactEmail = user.Email,
                    PhoneNumber = user.PhoneNumber,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };
            }

            return View(profile);
        }

        // POST: UserProfile/CreateOrUpdate
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateOrUpdate(UserProfile model, IFormFile? identityCardFrontImage, IFormFile? identityCardBackImage)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return NotFound();

            // Đảm bảo UserId được set
            model.UserId = user.Id;

            // Bỏ qua validation cho một số trường không bắt buộc
            ModelState.Remove("UserId");
            ModelState.Remove("User");
            ModelState.Remove("VerificationStatus");
            ModelState.Remove("VerifiedBy");
            ModelState.Remove("VerifiedAt");
            ModelState.Remove("VerificationNotes");
            ModelState.Remove("CreatedAt");
            ModelState.Remove("UpdatedAt");

            // Bỏ qua validation cho các trường file upload
            ModelState.Remove("IdentityCardFrontImage");
            ModelState.Remove("IdentityCardBackImage");
            ModelState.Remove("identityCardFrontImage");
            ModelState.Remove("identityCardBackImage");

            // Thêm validation thủ công cho các trường bắt buộc
            if (string.IsNullOrWhiteSpace(model.FullName))
            {
                ModelState.AddModelError("FullName", "Họ và tên là bắt buộc.");
            }

            if (string.IsNullOrWhiteSpace(model.IdentityCardNumber))
            {
                ModelState.AddModelError("IdentityCardNumber", "Số căn cước công dân / CMND là bắt buộc.");
            }

            if (string.IsNullOrWhiteSpace(model.PermanentAddress))
            {
                ModelState.AddModelError("PermanentAddress", "Địa chỉ thường trú là bắt buộc.");
            }

            // Validate lại model sau khi remove các field không cần validate
            TryValidateModel(model);

            // Xử lý upload ảnh căn cước mặt trước
            if (identityCardFrontImage != null && identityCardFrontImage.Length > 0)
            {
                if (identityCardFrontImage.Length > 5 * 1024 * 1024) // 5MB
                {
                    ModelState.AddModelError("identityCardFrontImage", "Ảnh không được lớn hơn 5MB.");
                }
                else
                {
                    string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/identity-cards");
                    Directory.CreateDirectory(uploadsFolder);

                    string fileName = $"{user.Id}_front_{Guid.NewGuid()}{Path.GetExtension(identityCardFrontImage.FileName)}";
                    string filePath = Path.Combine(uploadsFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await identityCardFrontImage.CopyToAsync(stream);
                    }

                    model.IdentityCardFrontImage = "/uploads/identity-cards/" + fileName;
                }
            }

            // Xử lý upload ảnh căn cước mặt sau
            if (identityCardBackImage != null && identityCardBackImage.Length > 0)
            {
                if (identityCardBackImage.Length > 5 * 1024 * 1024) // 5MB
                {
                    ModelState.AddModelError("identityCardBackImage", "Ảnh không được lớn hơn 5MB.");
                }
                else
                {
                    string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/identity-cards");
                    Directory.CreateDirectory(uploadsFolder);

                    string fileName = $"{user.Id}_back_{Guid.NewGuid()}{Path.GetExtension(identityCardBackImage.FileName)}";
                    string filePath = Path.Combine(uploadsFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await identityCardBackImage.CopyToAsync(stream);
                    }

                    model.IdentityCardBackImage = "/uploads/identity-cards/" + fileName;
                }
            }

            if (ModelState.IsValid)
            {
                var existingProfile = await _context.UserProfiles
                    .FirstOrDefaultAsync(p => p.UserId == user.Id);

                if (existingProfile == null)
                {
                    // Tạo mới
                    model.UserId = user.Id;
                    model.CreatedAt = DateTime.Now;
                    model.UpdatedAt = DateTime.Now;
                    if (string.IsNullOrEmpty(model.VerificationStatus))
                        model.VerificationStatus = "Chờ xác nhận";

                    // Cập nhật FullName trong ApplicationUser nếu có
                    if (!string.IsNullOrEmpty(model.FullName))
                    {
                        user.FullName = model.FullName;
                        await _userManager.UpdateAsync(user);
                    }

                    _context.UserProfiles.Add(model);
                }
                else
                {
                    // Cập nhật
                    existingProfile.FullName = model.FullName;
                    existingProfile.DateOfBirth = model.DateOfBirth;
                    existingProfile.IdentityCardNumber = model.IdentityCardNumber;
                    existingProfile.IdentityCardIssueDate = model.IdentityCardIssueDate;
                    existingProfile.IdentityCardIssuePlace = model.IdentityCardIssuePlace;
                    existingProfile.PermanentAddress = model.PermanentAddress;
                    existingProfile.CurrentAddress = model.CurrentAddress;
                    existingProfile.PhoneNumber = model.PhoneNumber;
                    existingProfile.ContactEmail = model.ContactEmail;
                    existingProfile.Gender = model.Gender;
                    existingProfile.Occupation = model.Occupation;
                    existingProfile.Notes = model.Notes;
                    existingProfile.UpdatedAt = DateTime.Now;

                    // Chỉ cập nhật ảnh nếu có upload mới
                    if (!string.IsNullOrEmpty(model.IdentityCardFrontImage))
                        existingProfile.IdentityCardFrontImage = model.IdentityCardFrontImage;
                    
                    if (!string.IsNullOrEmpty(model.IdentityCardBackImage))
                        existingProfile.IdentityCardBackImage = model.IdentityCardBackImage;

                    // Nếu chưa được xác nhận, reset về "Chờ xác nhận" khi cập nhật
                    if (existingProfile.VerificationStatus != "Đã xác nhận")
                    {
                        existingProfile.VerificationStatus = "Chờ xác nhận";
                    }

                    // Cập nhật FullName trong ApplicationUser
                    if (!string.IsNullOrEmpty(model.FullName))
                    {
                        user.FullName = model.FullName;
                        await _userManager.UpdateAsync(user);
                    }

                    model = existingProfile; // Gán lại để giữ thông tin đầy đủ
                }

                try
                {
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Cập nhật thông tin thành công!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Có lỗi xảy ra khi lưu dữ liệu: " + ex.Message);
                }
            }

            // Nếu có lỗi, load lại dữ liệu từ database để hiển thị
            var profile = await _context.UserProfiles
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.UserId == user.Id);

            if (profile != null)
            {
                // Giữ lại ảnh cũ nếu không upload mới
                if (string.IsNullOrEmpty(model.IdentityCardFrontImage) && !string.IsNullOrEmpty(profile.IdentityCardFrontImage))
                    model.IdentityCardFrontImage = profile.IdentityCardFrontImage;
                
                if (string.IsNullOrEmpty(model.IdentityCardBackImage) && !string.IsNullOrEmpty(profile.IdentityCardBackImage))
                    model.IdentityCardBackImage = profile.IdentityCardBackImage;

                model.Id = profile.Id;
                model.VerificationStatus = profile.VerificationStatus;
                model.VerificationNotes = profile.VerificationNotes;
                model.VerifiedBy = profile.VerifiedBy;
                model.VerifiedAt = profile.VerifiedAt;
                model.CreatedAt = profile.CreatedAt;
            }

            return View("Index", model);
        }

        // GET: UserProfile/Manage - Admin xem danh sách profiles
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Manage(string keyword, string status)
        {
            IQueryable<UserProfile> query = _context.UserProfiles
                .Include(p => p.User)
                .AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(p => 
                    p.FullName.Contains(keyword) || 
                    p.User.UserName.Contains(keyword) ||
                    p.IdentityCardNumber.Contains(keyword) ||
                    p.ContactEmail.Contains(keyword));
            }

            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(p => p.VerificationStatus == status);
            }

            var profiles = await query.OrderByDescending(p => p.CreatedAt).ToListAsync();
            return View(profiles);
        }

        // GET: UserProfile/Details - Admin xem chi tiết profile
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Details(int id)
        {
            var profile = await _context.UserProfiles
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (profile == null)
                return NotFound();

            return View(profile);
        }

        // POST: UserProfile/Verify - Admin xác nhận profile
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Verify(int id, string status, string verificationNotes)
        {
            var profile = await _context.UserProfiles
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (profile == null)
                return NotFound();

            var adminUser = await _userManager.GetUserAsync(User);

            profile.VerificationStatus = status;
            profile.VerificationNotes = verificationNotes;
            profile.VerifiedBy = adminUser?.FullName ?? adminUser?.UserName ?? "Admin";
            profile.VerifiedAt = DateTime.Now;
            profile.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Đã cập nhật trạng thái xác nhận thành: {status}";
            return RedirectToAction(nameof(Details), new { id });
        }
    }
}

