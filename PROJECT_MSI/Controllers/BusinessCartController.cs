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
    public class BusinessCartController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public BusinessCartController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: BusinessCart - Xem giỏ hàng doanh nghiệp
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return NotFound();

            // Kiểm tra xem tài khoản có phải là doanh nghiệp đã được xác nhận không
            var businessProfile = await _context.BusinessProfiles
                .FirstOrDefaultAsync(bp => bp.UserId == user.Id && bp.VerificationStatus == "Đã xác nhận");

            if (businessProfile == null)
            {
                TempData["ErrorMessage"] = "Tài khoản của bạn chưa được xác nhận là tài khoản doanh nghiệp.";
                return RedirectToAction("Index", "Home");
            }

            var cartItems = await _context.BusinessCartItems
                .Include(ci => ci.Product)
                .ThenInclude(p => p.Category)
                .Where(ci => ci.UserId == user.Id)
                .OrderByDescending(ci => ci.AddedAt)
                .ToListAsync();

            // Tính tổng tiền
            decimal totalPrice = 0;
            foreach (var item in cartItems)
            {
                if (item.Product != null && item.RentalDate <= item.ReturnDate)
                {
                    var days = (item.ReturnDate - item.RentalDate).Days + 1;
                    totalPrice += item.Product.PricePerDay * item.Quantity * days;
                }
            }

            ViewBag.TotalPrice = totalPrice;
            ViewBag.BusinessProfile = businessProfile;

            return View(cartItems);
        }

        // POST: BusinessCart/AddToCart
        [HttpPost]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> AddToCart(int productId, int quantity, DateTime rentalDate, DateTime returnDate, string? notes)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            // Kiểm tra xem tài khoản có phải là doanh nghiệp đã được xác nhận không
            var businessProfile = await _context.BusinessProfiles
                .FirstOrDefaultAsync(bp => bp.UserId == user.Id && bp.VerificationStatus == "Đã xác nhận");

            if (businessProfile == null)
            {
                return Json(new { success = false, message = "Tài khoản của bạn chưa được xác nhận là tài khoản doanh nghiệp." });
            }

            var product = await _context.Products.FindAsync(productId);
            if (product == null)
            {
                return Json(new { success = false, message = "Không tìm thấy sản phẩm." });
            }

            // Kiểm tra số lượng có đủ không
            if (product.QuantityAvailable < quantity)
            {
                return Json(new { success = false, message = $"Sản phẩm chỉ còn {product.QuantityAvailable} sản phẩm." });
            }

            // Kiểm tra ngày thuê và ngày trả
            if (rentalDate >= returnDate)
            {
                return Json(new { success = false, message = "Ngày trả phải sau ngày thuê." });
            }

            if (rentalDate < DateTime.Today)
            {
                return Json(new { success = false, message = "Ngày thuê không thể là ngày trong quá khứ." });
            }

            // Kiểm tra xem sản phẩm đã có trong giỏ hàng chưa
            var existingItem = await _context.BusinessCartItems
                .FirstOrDefaultAsync(ci => ci.UserId == user.Id && ci.ProductId == productId 
                    && ci.RentalDate == rentalDate && ci.ReturnDate == returnDate);

            if (existingItem != null)
            {
                // Cập nhật số lượng
                existingItem.Quantity += quantity;
                existingItem.Notes = notes;
                existingItem.AddedAt = DateTime.Now;
            }
            else
            {
                // Thêm mới vào giỏ hàng
                var cartItem = new BusinessCartItem
                {
                    UserId = user.Id,
                    ProductId = productId,
                    Quantity = quantity,
                    RentalDate = rentalDate,
                    ReturnDate = returnDate,
                    Notes = notes,
                    AddedAt = DateTime.Now
                };
                _context.BusinessCartItems.Add(cartItem);
            }

            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Đã thêm vào giỏ hàng doanh nghiệp thành công!" });
        }

        // POST: BusinessCart/UpdateQuantity
        [HttpPost]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> UpdateQuantity(int cartItemId, int quantity)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            var cartItem = await _context.BusinessCartItems
                .Include(ci => ci.Product)
                .FirstOrDefaultAsync(ci => ci.Id == cartItemId && ci.UserId == user.Id);

            if (cartItem == null)
            {
                return Json(new { success = false, message = "Không tìm thấy sản phẩm trong giỏ hàng." });
            }

            if (quantity <= 0)
            {
                return Json(new { success = false, message = "Số lượng phải lớn hơn 0." });
            }

            // Kiểm tra số lượng có đủ không
            if (cartItem.Product != null && cartItem.Product.QuantityAvailable < quantity)
            {
                return Json(new { success = false, message = $"Sản phẩm chỉ còn {cartItem.Product.QuantityAvailable} sản phẩm." });
            }

            cartItem.Quantity = quantity;
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Đã cập nhật số lượng thành công." });
        }

        // POST: BusinessCart/Remove
        [HttpPost]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> Remove(int cartItemId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            var cartItem = await _context.BusinessCartItems
                .FirstOrDefaultAsync(ci => ci.Id == cartItemId && ci.UserId == user.Id);

            if (cartItem == null)
            {
                return Json(new { success = false, message = "Không tìm thấy sản phẩm trong giỏ hàng." });
            }

            _context.BusinessCartItems.Remove(cartItem);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Đã xóa sản phẩm khỏi giỏ hàng." });
        }

        // GET: BusinessCart/Checkout
        public async Task<IActionResult> Checkout()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return NotFound();

            // Kiểm tra xem tài khoản có phải là doanh nghiệp đã được xác nhận không
            var businessProfile = await _context.BusinessProfiles
                .FirstOrDefaultAsync(bp => bp.UserId == user.Id && bp.VerificationStatus == "Đã xác nhận");

            if (businessProfile == null)
            {
                TempData["ErrorMessage"] = "Tài khoản của bạn chưa được xác nhận là tài khoản doanh nghiệp.";
                return RedirectToAction("Index", "Home");
            }

            var cartItems = await _context.BusinessCartItems
                .Include(ci => ci.Product)
                .ThenInclude(p => p.Category)
                .Where(ci => ci.UserId == user.Id)
                .ToListAsync();

            if (!cartItems.Any())
            {
                TempData["ErrorMessage"] = "Giỏ hàng của bạn đang trống.";
                return RedirectToAction(nameof(Index));
            }

            // Tính tổng tiền
            decimal totalPrice = 0;
            foreach (var item in cartItems)
            {
                if (item.Product != null && item.RentalDate <= item.ReturnDate)
                {
                    var days = (item.ReturnDate - item.RentalDate).Days + 1;
                    totalPrice += item.Product.PricePerDay * item.Quantity * days;
                }
            }

            ViewBag.TotalPrice = totalPrice;
            ViewBag.BusinessProfile = businessProfile;

            return View(cartItems);
        }

        // POST: BusinessCart/Checkout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(string address, string phoneNumber, string? terms)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return NotFound();

            // Kiểm tra xem tài khoản có phải là doanh nghiệp đã được xác nhận không
            var businessProfile = await _context.BusinessProfiles
                .FirstOrDefaultAsync(bp => bp.UserId == user.Id && bp.VerificationStatus == "Đã xác nhận");

            if (businessProfile == null)
            {
                TempData["ErrorMessage"] = "Tài khoản của bạn chưa được xác nhận là tài khoản doanh nghiệp.";
                return RedirectToAction("Index", "Home");
            }

            var cartItems = await _context.BusinessCartItems
                .Include(ci => ci.Product)
                .Where(ci => ci.UserId == user.Id)
                .ToListAsync();

            if (!cartItems.Any())
            {
                TempData["ErrorMessage"] = "Giỏ hàng của bạn đang trống.";
                return RedirectToAction(nameof(Index));
            }

            // Kiểm tra số lượng sản phẩm còn đủ không
            foreach (var item in cartItems)
            {
                if (item.Product == null)
                {
                    TempData["ErrorMessage"] = "Có sản phẩm không hợp lệ trong giỏ hàng.";
                    return RedirectToAction(nameof(Index));
                }

                if (item.Product.QuantityAvailable < item.Quantity)
                {
                    TempData["ErrorMessage"] = $"Sản phẩm {item.Product.Name} chỉ còn {item.Product.QuantityAvailable} sản phẩm.";
                    return RedirectToAction(nameof(Index));
                }
            }

            // Tạo group ID cho các đơn hàng từ giỏ hàng doanh nghiệp
            var groupId = $"BUSINESS_{user.Id}_{DateTime.Now.Ticks}";

            // Tính tổng tiền và tạo các đơn hàng
            decimal totalPrice = 0;
            var orders = new List<RentalOrder>();

            foreach (var item in cartItems)
            {
                if (item.Product != null && item.RentalDate <= item.ReturnDate)
                {
                    var days = (item.ReturnDate - item.RentalDate).Days + 1;
                    var pricePerItem = item.Product.PricePerDay * days;
                    var itemTotal = pricePerItem * item.Quantity;
                    totalPrice += itemTotal;

                    // Tạo nhiều đơn hàng cho mỗi sản phẩm (mỗi đơn = 1 sản phẩm)
                    for (int i = 0; i < item.Quantity; i++)
                    {
                        var order = new RentalOrder
                        {
                            UserId = user.Id,
                            ProductId = item.ProductId,
                            RentalDate = item.RentalDate,
                            ReturnDate = item.ReturnDate,
                            TotalPrice = pricePerItem,
                            OriginalPrice = pricePerItem,
                            Status = "Chờ xác nhận",
                            Address = address,
                            PhoneNumber = phoneNumber,
                            TermsAccepted = !string.IsNullOrEmpty(terms),
                            CartOrderGroupId = groupId
                        };

                        orders.Add(order);
                    }

                    // Trừ số lượng sản phẩm
                    item.Product.QuantityAvailable -= item.Quantity;
                }
            }

            // Thêm tất cả đơn hàng vào database
            _context.RentalOrders.AddRange(orders);

            // Xóa tất cả items trong giỏ hàng
            _context.BusinessCartItems.RemoveRange(cartItems);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đã tạo đơn hàng doanh nghiệp thành công!";
            return RedirectToAction("GenerateQRCode", "Payment", new { 
                amount = totalPrice, 
                description = $"Thanh toán đơn hàng doanh nghiệp - {businessProfile.CompanyName}", 
                rentalOrderId = orders.First().Id 
            });
        }
    }
}

