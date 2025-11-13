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
    public class BusinessProfileController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public BusinessProfileController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: BusinessProfile - Xem/Chỉnh sửa profile doanh nghiệp
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return NotFound();

            var profile = await _context.BusinessProfiles
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.UserId == user.Id);

            if (profile == null)
            {
                // Chưa có profile, chuyển đến trang tạo mới
                return RedirectToAction(nameof(Create));
            }

            return View(profile);
        }

        // GET: BusinessProfile/Create
        public async Task<IActionResult> Create()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return NotFound();

            // Kiểm tra xem đã có profile chưa
            var existingProfile = await _context.BusinessProfiles
                .FirstOrDefaultAsync(p => p.UserId == user.Id);

            if (existingProfile != null)
            {
                return RedirectToAction(nameof(Index));
            }

            // Kiểm tra xem đã có UserProfile chưa - nếu có thì không cho tạo BusinessProfile
            var userProfile = await _context.UserProfiles
                .FirstOrDefaultAsync(p => p.UserId == user.Id && p.VerificationStatus == "Đã xác nhận");

            if (userProfile != null)
            {
                TempData["ErrorMessage"] = "Tài khoản của bạn đã được xác nhận là tài khoản thông thường. Không thể tạo tài khoản doanh nghiệp.";
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        // POST: BusinessProfile/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BusinessProfile model, IFormFile? businessLicenseImage, IFormFile? businessRegistrationImage)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return NotFound();

            // Kiểm tra xem đã có profile chưa
            var existingProfile = await _context.BusinessProfiles
                .FirstOrDefaultAsync(p => p.UserId == user.Id);

            if (existingProfile != null)
            {
                return RedirectToAction(nameof(Index));
            }

            // Kiểm tra xem đã có UserProfile đã xác nhận chưa
            var userProfile = await _context.UserProfiles
                .FirstOrDefaultAsync(p => p.UserId == user.Id && p.VerificationStatus == "Đã xác nhận");

            if (userProfile != null)
            {
                TempData["ErrorMessage"] = "Tài khoản của bạn đã được xác nhận là tài khoản thông thường. Không thể tạo tài khoản doanh nghiệp.";
                return RedirectToAction("Index", "Home");
            }

            // Bỏ qua validation cho các trường không cần validate
            ModelState.Remove("UserId");
            ModelState.Remove("User");
            ModelState.Remove("VerificationStatus");
            ModelState.Remove("VerifiedBy");
            ModelState.Remove("VerifiedAt");
            ModelState.Remove("VerificationNotes");
            ModelState.Remove("CreatedAt");
            ModelState.Remove("UpdatedAt");
            ModelState.Remove("BusinessLicenseImage");
            ModelState.Remove("BusinessRegistrationImage");

            if (ModelState.IsValid)
            {
                model.UserId = user.Id;
                model.CreatedAt = DateTime.Now;
                model.UpdatedAt = DateTime.Now;
                model.VerificationStatus = "Chờ xác nhận";

                // Xử lý upload ảnh
                if (businessLicenseImage != null && businessLicenseImage.Length > 0)
                {
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "business");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }
                    var fileName = $"license_{user.Id}_{DateTime.Now.Ticks}{Path.GetExtension(businessLicenseImage.FileName)}";
                    var filePath = Path.Combine(uploadsFolder, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await businessLicenseImage.CopyToAsync(stream);
                    }
                    model.BusinessLicenseImage = $"/uploads/business/{fileName}";
                }

                if (businessRegistrationImage != null && businessRegistrationImage.Length > 0)
                {
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "business");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }
                    var fileName = $"registration_{user.Id}_{DateTime.Now.Ticks}{Path.GetExtension(businessRegistrationImage.FileName)}";
                    var filePath = Path.Combine(uploadsFolder, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await businessRegistrationImage.CopyToAsync(stream);
                    }
                    model.BusinessRegistrationImage = $"/uploads/business/{fileName}";
                }

                _context.BusinessProfiles.Add(model);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Đã gửi yêu cầu xác nhận tài khoản doanh nghiệp. Vui lòng chờ admin xác nhận.";
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        // GET: BusinessProfile/Edit
        public async Task<IActionResult> Edit()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return NotFound();

            var profile = await _context.BusinessProfiles
                .FirstOrDefaultAsync(p => p.UserId == user.Id);

            if (profile == null)
            {
                return NotFound();
            }

            // Chỉ cho phép chỉnh sửa nếu chưa được xác nhận
            if (profile.VerificationStatus == "Đã xác nhận")
            {
                TempData["ErrorMessage"] = "Không thể chỉnh sửa thông tin doanh nghiệp đã được xác nhận.";
                return RedirectToAction(nameof(Index));
            }

            return View(profile);
        }

        // POST: BusinessProfile/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(BusinessProfile model, IFormFile? businessLicenseImage, IFormFile? businessRegistrationImage)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return NotFound();

            var profile = await _context.BusinessProfiles
                .FirstOrDefaultAsync(p => p.UserId == user.Id);

            if (profile == null)
            {
                return NotFound();
            }

            // Chỉ cho phép chỉnh sửa nếu chưa được xác nhận
            if (profile.VerificationStatus == "Đã xác nhận")
            {
                TempData["ErrorMessage"] = "Không thể chỉnh sửa thông tin doanh nghiệp đã được xác nhận.";
                return RedirectToAction(nameof(Index));
            }

            if (ModelState.IsValid)
            {
                profile.CompanyName = model.CompanyName;
                profile.TaxCode = model.TaxCode;
                profile.HeadOfficeAddress = model.HeadOfficeAddress;
                profile.PhoneNumber = model.PhoneNumber;
                profile.ContactEmail = model.ContactEmail;
                profile.LegalRepresentative = model.LegalRepresentative;
                profile.RepresentativePosition = model.RepresentativePosition;
                profile.RepresentativePhone = model.RepresentativePhone;
                profile.RepresentativeEmail = model.RepresentativeEmail;
                profile.BusinessField = model.BusinessField;
                profile.Description = model.Description;
                profile.UpdatedAt = DateTime.Now;

                // Xử lý upload ảnh mới nếu có
                if (businessLicenseImage != null && businessLicenseImage.Length > 0)
                {
                    // Xóa ảnh cũ nếu có
                    if (!string.IsNullOrEmpty(profile.BusinessLicenseImage))
                    {
                        var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", profile.BusinessLicenseImage.TrimStart('/'));
                        if (System.IO.File.Exists(oldPath))
                        {
                            System.IO.File.Delete(oldPath);
                        }
                    }

                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "business");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }
                    var fileName = $"license_{user.Id}_{DateTime.Now.Ticks}{Path.GetExtension(businessLicenseImage.FileName)}";
                    var filePath = Path.Combine(uploadsFolder, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await businessLicenseImage.CopyToAsync(stream);
                    }
                    profile.BusinessLicenseImage = $"/uploads/business/{fileName}";
                }

                if (businessRegistrationImage != null && businessRegistrationImage.Length > 0)
                {
                    // Xóa ảnh cũ nếu có
                    if (!string.IsNullOrEmpty(profile.BusinessRegistrationImage))
                    {
                        var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", profile.BusinessRegistrationImage.TrimStart('/'));
                        if (System.IO.File.Exists(oldPath))
                        {
                            System.IO.File.Delete(oldPath);
                        }
                    }

                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "business");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }
                    var fileName = $"registration_{user.Id}_{DateTime.Now.Ticks}{Path.GetExtension(businessRegistrationImage.FileName)}";
                    var filePath = Path.Combine(uploadsFolder, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await businessRegistrationImage.CopyToAsync(stream);
                    }
                    profile.BusinessRegistrationImage = $"/uploads/business/{fileName}";
                }

                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Đã cập nhật thông tin doanh nghiệp thành công.";
                return RedirectToAction(nameof(Index));
            }

            return View(profile);
        }

        // GET: BusinessProfile/Manage - Admin xem danh sách business profiles
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Manage(string keyword, string status)
        {
            IQueryable<BusinessProfile> query = _context.BusinessProfiles
                .Include(p => p.User)
                .AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(p => 
                    p.CompanyName.Contains(keyword) || 
                    p.TaxCode.Contains(keyword) ||
                    (p.User != null && p.User.UserName.Contains(keyword)) ||
                    p.ContactEmail.Contains(keyword));
            }

            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(p => p.VerificationStatus == status);
            }

            var profiles = await query.OrderByDescending(p => p.CreatedAt).ToListAsync();
            
            // Set ViewBag cho filter
            ViewBag.Keyword = keyword;
            ViewBag.Status = status;
            
            return View(profiles);
        }

        // GET: BusinessProfile/AdminDetails - Admin xem chi tiết business profile
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AdminDetails(int id)
        {
            var profile = await _context.BusinessProfiles
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (profile == null)
                return NotFound();

            return View(profile);
        }

        // POST: BusinessProfile/Verify - Admin xác nhận business profile
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Verify(int id, string status, string verificationNotes)
        {
            var profile = await _context.BusinessProfiles
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (profile == null)
                return NotFound();

            var adminUser = await _userManager.GetUserAsync(User);

            var oldStatus = profile.VerificationStatus;
            profile.VerificationStatus = status;
            profile.VerificationNotes = verificationNotes;
            profile.VerifiedBy = adminUser?.FullName ?? adminUser?.UserName ?? "Admin";
            profile.VerifiedAt = DateTime.Now;
            profile.UpdatedAt = DateTime.Now;

            // Nếu xác nhận thành công, đánh dấu user là business account và hủy xác nhận UserProfile nếu có
            if (status == "Đã xác nhận" && oldStatus != "Đã xác nhận")
            {
                if (profile.User != null)
                {
                    profile.User.IsBusinessAccount = true;
                    await _userManager.UpdateAsync(profile.User);

                    // Hủy xác nhận UserProfile nếu có
                    var userProfile = await _context.UserProfiles
                        .FirstOrDefaultAsync(up => up.UserId == profile.User.Id && up.VerificationStatus == "Đã xác nhận");
                    if (userProfile != null)
                    {
                        userProfile.VerificationStatus = "Từ chối";
                        userProfile.VerificationNotes = "Tài khoản đã được xác nhận là tài khoản doanh nghiệp.";
                        userProfile.VerifiedBy = adminUser?.FullName ?? adminUser?.UserName ?? "Admin";
                        userProfile.VerifiedAt = DateTime.Now;
                    }
                }
            }
            else if (status != "Đã xác nhận" && oldStatus == "Đã xác nhận")
            {
                // Nếu hủy xác nhận, bỏ đánh dấu business account
                if (profile.User != null)
                {
                    profile.User.IsBusinessAccount = false;
                    await _userManager.UpdateAsync(profile.User);
                }
            }

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Đã cập nhật trạng thái xác nhận thành: {status}";
            return RedirectToAction(nameof(AdminDetails), new { id });
        }
    }
}

