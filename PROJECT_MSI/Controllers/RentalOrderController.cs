using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CosplayRentalWeb.Data;
using PROJECT_MSI.Models;

namespace PROJECT_MSI.Controllers
{
    public class GroupedOrderViewModel
    {
        public string GroupId { get; set; } = string.Empty;
        public bool IsCartOrder { get; set; }
        public List<RentalOrder> Orders { get; set; } = new List<RentalOrder>();
    }

    [Authorize]
    public class RentalOrderController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public RentalOrderController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index(string keyword)
        {
            var user = await _userManager.GetUserAsync(User);
            IQueryable<RentalOrder> query = _context.RentalOrders
                .Include(o => o.Product)
                .Where(o => o.UserId == user.Id && o.Status == "Chờ xác nhận"); // Chỉ hiển thị đơn chờ xác nhận

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(o => o.Product.Name.Contains(keyword));
            }

            var orders = await query.OrderByDescending(o => o.Id).ToListAsync();
            
            // Nhóm các đơn hàng từ giỏ hàng (có cùng CartOrderGroupId)
            var groupedOrders = orders
                .GroupBy(o => !string.IsNullOrEmpty(o.CartOrderGroupId) ? o.CartOrderGroupId : $"single_{o.Id}") // Nhóm theo CartOrderGroupId, nếu null thì mỗi đơn là một nhóm
                .Select(g => new GroupedOrderViewModel
                {
                    GroupId = g.Key,
                    IsCartOrder = !string.IsNullOrEmpty(g.First().CartOrderGroupId), // Coi là cart order nếu có CartOrderGroupId
                    Orders = g.OrderByDescending(o => o.Id).ToList()
                })
                .OrderByDescending(g => g.Orders.First().Id)
                .ToList();
            
            ViewBag.GroupedOrders = groupedOrders;
            return View(orders);
        }

        [HttpGet]
        public async Task<IActionResult> Create(int? productId)
        {
            var user = await _userManager.GetUserAsync(User);
            var products = await _context.Products.AsNoTracking().ToListAsync();
            Console.WriteLine($"Số lượng sản phẩm trong ViewBag: {products.Count}, productId từ route: {productId}");
            if (productId.HasValue)
            {
                Console.WriteLine($"Tham số route productId: {productId.Value}");
            }
            else
            {
                Console.WriteLine("Không tìm thấy productId trong tham số route.");
            }
            Console.WriteLine($"Danh sách ID sản phẩm có sẵn: {string.Join(", ", products.Select(p => p.Id))}");
            ViewBag.Products = products;
            var model = new RentalOrder
            {
                RentalDate = DateTime.Today,
                ReturnDate = DateTime.Today.AddDays(1)
            };
            if (productId.HasValue && products.Any(p => p.Id == productId.Value))
            {
                model.ProductId = productId.Value;
                Console.WriteLine($"Đã chọn productId: {model.ProductId}");
            }
            else
            {
                Console.WriteLine("productId không hợp lệ hoặc không tìm thấy trong danh sách sản phẩm.");
            }

            // Lấy thông tin rank của user
            var userMembership = await _context.UserMemberships
                .Include(um => um.MembershipRank)
                .FirstOrDefaultAsync(um => um.UserId == user.Id);
            ViewBag.UserMembership = userMembership;

            // Lấy danh sách voucher hợp lệ của user
            var now = DateTime.Now;
            var validVouchers = await _context.UserVouchers
                .Include(uv => uv.Voucher)
                .Where(uv => uv.UserId == user.Id && 
                            !uv.IsUsed && 
                            uv.Voucher != null && 
                            uv.Voucher.IsActive &&
                            (uv.Voucher.IsPermanent || 
                             (uv.Voucher.ValidFrom.HasValue && uv.Voucher.ValidTo.HasValue && 
                              now >= uv.Voucher.ValidFrom.Value && now <= uv.Voucher.ValidTo.Value)))
                .ToListAsync();
            ViewBag.ValidVouchers = validVouchers;

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RentalOrder model, DateTime rentalDate, DateTime returnDate, int? voucherId = null)
        {
            Console.WriteLine($"productId: {model.ProductId}, rentalDate: {rentalDate}, returnDate: {returnDate}, voucherId: {voucherId}");
            
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            if (returnDate <= rentalDate)
            {
                ModelState.AddModelError("", "Ngày trả phải sau ngày thuê.");
                ViewBag.Products = await _context.Products.ToListAsync();
                
                var userMembershipTemp = await _context.UserMemberships
                    .Include(um => um.MembershipRank)
                    .FirstOrDefaultAsync(um => um.UserId == user.Id);
                ViewBag.UserMembership = userMembershipTemp;
                
                var now = DateTime.Now;
                var validVouchers = await _context.UserVouchers
                    .Include(uv => uv.Voucher)
                    .Where(uv => uv.UserId == user.Id && 
                                !uv.IsUsed && 
                                uv.Voucher != null && 
                                uv.Voucher.IsActive &&
                                (uv.Voucher.IsPermanent || 
                                 (uv.Voucher.ValidFrom.HasValue && uv.Voucher.ValidTo.HasValue && 
                                  now >= uv.Voucher.ValidFrom.Value && now <= uv.Voucher.ValidTo.Value)))
                    .ToListAsync();
                ViewBag.ValidVouchers = validVouchers;
                
                return View(model);
            }

            var product = await _context.Products.FindAsync(model.ProductId);
            if (product == null)
            {
                Console.WriteLine($"Không tìm thấy sản phẩm cho ID: {model.ProductId}");
                return NotFound();
            }

            // Kiểm tra số lượng sản phẩm có đủ không
            if (product.QuantityAvailable < 1)
            {
                ModelState.AddModelError("", "Sản phẩm hiện đã hết hàng.");
                ViewBag.Products = await _context.Products.ToListAsync();
                
                var userMembershipTemp = await _context.UserMemberships
                    .Include(um => um.MembershipRank)
                    .FirstOrDefaultAsync(um => um.UserId == user.Id);
                ViewBag.UserMembership = userMembershipTemp;
                
                var now = DateTime.Now;
                var validVouchers = await _context.UserVouchers
                    .Include(uv => uv.Voucher)
                    .Where(uv => uv.UserId == user.Id && 
                                !uv.IsUsed && 
                                uv.Voucher != null && 
                                uv.Voucher.IsActive &&
                                (uv.Voucher.IsPermanent || 
                                 (uv.Voucher.ValidFrom.HasValue && uv.Voucher.ValidTo.HasValue && 
                                  now >= uv.Voucher.ValidFrom.Value && now <= uv.Voucher.ValidTo.Value)))
                    .ToListAsync();
                ViewBag.ValidVouchers = validVouchers;
                
                return View(model);
            }

            var days = (returnDate - rentalDate).Days;
            var originalPrice = days * product.PricePerDay;

            if (!model.TermsAccepted)
            {
                ModelState.AddModelError("TermsAccepted", "Bạn phải đồng ý với điều khoản để tiếp tục.");
                ViewBag.Products = await _context.Products.ToListAsync();
                
                var userMembershipTemp = await _context.UserMemberships
                    .Include(um => um.MembershipRank)
                    .FirstOrDefaultAsync(um => um.UserId == user.Id);
                ViewBag.UserMembership = userMembershipTemp;
                
                var now = DateTime.Now;
                var validVouchers = await _context.UserVouchers
                    .Include(uv => uv.Voucher)
                    .Where(uv => uv.UserId == user.Id && 
                                !uv.IsUsed && 
                                uv.Voucher != null && 
                                uv.Voucher.IsActive &&
                                (uv.Voucher.IsPermanent || 
                                 (uv.Voucher.ValidFrom.HasValue && uv.Voucher.ValidTo.HasValue && 
                                  now >= uv.Voucher.ValidFrom.Value && now <= uv.Voucher.ValidTo.Value)))
                    .ToListAsync();
                ViewBag.ValidVouchers = validVouchers;
                
                return View(model);
            }

            // Tính discount từ rank
            decimal membershipDiscount = 0;
            decimal membershipDiscountAmount = 0;
            var userMembership = await _context.UserMemberships
                .Include(um => um.MembershipRank)
                .FirstOrDefaultAsync(um => um.UserId == user.Id);
            
            if (userMembership?.MembershipRank != null)
            {
                membershipDiscount = userMembership.MembershipRank.DiscountPercentage;
                membershipDiscountAmount = originalPrice * (membershipDiscount / 100);
            }

            // Tính discount từ voucher
            decimal voucherDiscount = 0;
            UserVoucher? usedVoucher = null;
            if (voucherId.HasValue)
            {
                usedVoucher = await _context.UserVouchers
                    .Include(uv => uv.Voucher)
                    .FirstOrDefaultAsync(uv => uv.Id == voucherId.Value && 
                                               uv.UserId == user.Id && 
                                               !uv.IsUsed &&
                                               uv.Voucher != null &&
                                               uv.Voucher.IsActive);

                if (usedVoucher?.Voucher != null)
                {
                    var now = DateTime.Now;
                    bool isValid = usedVoucher.Voucher.IsPermanent || 
                                   (usedVoucher.Voucher.ValidFrom.HasValue && 
                                    usedVoucher.Voucher.ValidTo.HasValue && 
                                    now >= usedVoucher.Voucher.ValidFrom.Value && 
                                    now <= usedVoucher.Voucher.ValidTo.Value);

                    if (isValid)
                    {
                        // Kiểm tra đơn hàng tối thiểu
                        decimal priceAfterMembershipDiscount = originalPrice - membershipDiscountAmount;
                        if (!usedVoucher.Voucher.MinOrderAmount.HasValue || 
                            priceAfterMembershipDiscount >= usedVoucher.Voucher.MinOrderAmount.Value)
                        {
                            if (usedVoucher.Voucher.DiscountType == "Percentage")
                            {
                                voucherDiscount = priceAfterMembershipDiscount * (usedVoucher.Voucher.DiscountValue / 100);
                                if (usedVoucher.Voucher.MaxDiscountAmount.HasValue && 
                                    voucherDiscount > usedVoucher.Voucher.MaxDiscountAmount.Value)
                                {
                                    voucherDiscount = usedVoucher.Voucher.MaxDiscountAmount.Value;
                                }
                            }
                            else // FixedAmount
                            {
                                voucherDiscount = usedVoucher.Voucher.DiscountValue;
                            }
                        }
                    }
                }
            }

            // Tính tổng giá cuối cùng
            decimal totalPrice = originalPrice - membershipDiscountAmount - voucherDiscount;
            if (totalPrice < 0) totalPrice = 0;

            var order = new RentalOrder
            {
                UserId = user.Id,
                ProductId = model.ProductId,
                RentalDate = rentalDate,
                ReturnDate = returnDate,
                OriginalPrice = originalPrice,
                MembershipDiscount = membershipDiscount,
                VoucherDiscount = voucherDiscount,
                UsedVoucherId = usedVoucher?.Id,
                TotalPrice = totalPrice,
                Status = "Chờ xác nhận",
                Address = model.Address,
                PhoneNumber = model.PhoneNumber,
                TermsAccepted = model.TermsAccepted
            };

            _context.RentalOrders.Add(order);
            
            // Trừ số lượng sản phẩm khi tạo đơn hàng
            product.QuantityAvailable -= 1;
            
            await _context.SaveChangesAsync();
            Console.WriteLine($"Đơn hàng được tạo với ID: {order.Id}");

            // Đánh dấu voucher đã sử dụng ngay khi tạo đơn (không đợi admin duyệt)
            if (usedVoucher != null && !usedVoucher.IsUsed)
            {
                usedVoucher.IsUsed = true;
                usedVoucher.UsedAt = DateTime.Now;
                usedVoucher.RentalOrderId = order.Id;

                // Tăng số lượng đã sử dụng của voucher
                var voucher = await _context.Vouchers.FindAsync(usedVoucher.VoucherId);
                if (voucher != null)
                {
                    voucher.UsedCount++;
                }

                await _context.SaveChangesAsync();
            }

            // Sử dụng Post-Redirect-Get pattern để tránh lỗi ERR_CACHE_MISS
            return RedirectToAction("GenerateQRCode", "Payment", new
            {
                amount = totalPrice,
                description = $"Thanh toán đơn thuê #{order.Id}",
                rentalOrderId = order.Id
            });
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Manage(string keyword, bool bulkOnly = false)
        {
            IQueryable<RentalOrder> query = _context.RentalOrders
                .Include(o => o.Product)
                .Include(o => o.User)
                .Where(o => o.Status == "Chờ xác nhận"); // Only show pending orders

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(o => o.Product.Name.Contains(keyword) || 
                                         o.User.UserName.Contains(keyword));
            }

            var orders = await query.OrderByDescending(o => o.Id).ToListAsync();
            
            // Nhóm các đơn hàng từ giỏ hàng (có cùng CartOrderGroupId)
            var groupedOrders = orders
                .GroupBy(o => !string.IsNullOrEmpty(o.CartOrderGroupId) ? o.CartOrderGroupId : $"single_{o.Id}") // Nhóm theo CartOrderGroupId, nếu null thì mỗi đơn là một nhóm
                .Select(g => new GroupedOrderViewModel
                {
                    GroupId = g.Key,
                    IsCartOrder = !string.IsNullOrEmpty(g.First().CartOrderGroupId) && g.Count() > 1, // Coi là cart order nếu có CartOrderGroupId và có nhiều hơn 1 sản phẩm
                    Orders = g.OrderByDescending(o => o.Id).ToList()
                })
                .Where(g => !bulkOnly || (g.IsCartOrder && g.Orders.Count > 1 && !string.IsNullOrEmpty(g.Orders.First().CartOrderGroupId))) // Nếu bulkOnly = true, chỉ hiển thị đơn giỏ hàng có nhiều hơn 1 sản phẩm và có CartOrderGroupId
                .OrderByDescending(g => g.Orders.First().Id)
                .ToList();
            
            ViewBag.GroupedOrders = groupedOrders;
            ViewBag.BulkOnly = bulkOnly;
            
            // Load user profiles for each order
            var userIds = orders.Select(o => o.UserId).Distinct().ToList();
            var profiles = await _context.UserProfiles
                .Where(p => userIds.Contains(p.UserId))
                .ToDictionaryAsync(p => p.UserId);
            
            ViewBag.UserProfiles = profiles;
            
            // Load business profiles for each order (for business accounts)
            var businessProfiles = await _context.BusinessProfiles
                .Where(bp => userIds.Contains(bp.UserId))
                .ToDictionaryAsync(bp => bp.UserId);
            
            ViewBag.BusinessProfiles = businessProfiles;
            
            return View(orders);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var order = await _context.RentalOrders
                .Include(o => o.Product)
                .FirstOrDefaultAsync(o => o.Id == id);
            if (order == null) return NotFound();

            var oldStatus = order.Status;
            order.Status = status;

            // Xử lý số lượng sản phẩm khi thay đổi trạng thái
            if (order.Product != null)
            {
                // Nếu hủy đơn (từ "Chờ xác nhận" hoặc "Đã duyệt")
                if ((status == "Đã hủy" || status == "Canceled") && 
                    (oldStatus == "Chờ xác nhận" || oldStatus == "Đã duyệt" || oldStatus == "Approved"))
                {
                    order.Product.QuantityAvailable += 1;
                }
                // Nếu duyệt lại đơn (từ "Đã hủy")
                else if ((status == "Đã duyệt" || status == "Approved") && 
                         (oldStatus == "Đã hủy" || oldStatus == "Canceled"))
                {
                    // Kiểm tra số lượng có đủ không
                    if (order.Product.QuantityAvailable < 1)
                    {
                        TempData["ErrorMessage"] = "Không thể duyệt đơn hàng vì sản phẩm đã hết hàng.";
                        return RedirectToAction(nameof(Manage));
                    }
                    order.Product.QuantityAvailable -= 1;
                }
            }

            // Nếu đơn hàng được duyệt, tích điểm cho user và đánh dấu voucher đã sử dụng
            if ((status == "Đã duyệt" || status == "Approved") && 
                (oldStatus != "Đã duyệt" && oldStatus != "Approved"))
            {
                // Tích điểm cho user (ví dụ: 1 điểm cho mỗi 10,000 VNĐ)
                var userMembership = await _context.UserMemberships
                    .Include(um => um.MembershipRank)
                    .FirstOrDefaultAsync(um => um.UserId == order.UserId);

                if (userMembership != null)
                {
                    // Tính điểm tích lũy (ví dụ: 1 điểm cho mỗi 10,000 VNĐ)
                    int pointsToAdd = (int)(order.TotalPrice / 10000);
                    userMembership.Points += pointsToAdd;
                    userMembership.UpdatedAt = DateTime.Now;

                    // Kiểm tra và nâng cấp rank nếu đủ điểm
                    var allRanks = await _context.MembershipRanks
                        .OrderByDescending(r => r.RequiredPoints)
                        .ToListAsync();

                    foreach (var rank in allRanks)
                    {
                        if (userMembership.Points >= rank.RequiredPoints)
                        {
                            if (userMembership.MembershipRankId != rank.Id)
                            {
                                userMembership.MembershipRankId = rank.Id;
                                userMembership.AchievedAt = DateTime.Now;
                            }
                            break;
                        }
                    }
                }
                else
                {
                    // Tạo user membership mới nếu chưa có
                    var lowestRank = await _context.MembershipRanks
                        .OrderBy(r => r.RequiredPoints)
                        .FirstOrDefaultAsync();

                    if (lowestRank != null)
                    {
                        int pointsToAdd = (int)(order.TotalPrice / 10000);
                        userMembership = new UserMembership
                        {
                            UserId = order.UserId,
                            MembershipRankId = lowestRank.Id,
                            Points = pointsToAdd,
                            AchievedAt = DateTime.Now
                        };
                        _context.UserMemberships.Add(userMembership);
                    }
                }

                // Voucher đã được đánh dấu sử dụng ngay khi tạo đơn, không cần xử lý lại ở đây
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Manage));
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateStatusGroup(string groupId, string status)
        {
            // Chuyển đổi status từ English sang Vietnamese nếu cần
            string statusToSet = status;
            if (status == "Approved")
                statusToSet = "Đã duyệt";
            else if (status == "Canceled")
                statusToSet = "Đã hủy";

            var orders = await _context.RentalOrders
                .Include(o => o.Product)
                .Where(o => o.CartOrderGroupId == groupId && o.Status == "Chờ xác nhận")
                .ToListAsync();

            if (!orders.Any())
                return NotFound();

            foreach (var order in orders)
            {
                var oldStatus = order.Status;
                order.Status = statusToSet;

                // Xử lý số lượng sản phẩm khi thay đổi trạng thái
                if (order.Product != null)
                {
                    // Nếu hủy đơn (từ "Chờ xác nhận" hoặc "Đã duyệt")
                    if ((statusToSet == "Đã hủy" || statusToSet == "Canceled") && 
                        (oldStatus == "Chờ xác nhận" || oldStatus == "Đã duyệt" || oldStatus == "Approved"))
                    {
                        order.Product.QuantityAvailable += 1;
                    }
                    // Nếu duyệt lại đơn (từ "Đã hủy")
                    else if ((statusToSet == "Đã duyệt" || statusToSet == "Approved") && 
                             (oldStatus == "Đã hủy" || oldStatus == "Canceled"))
                    {
                        // Kiểm tra số lượng có đủ không
                        if (order.Product.QuantityAvailable < 1)
                        {
                            TempData["ErrorMessage"] = $"Không thể duyệt đơn hàng #{order.Id} vì sản phẩm {order.Product.Name} đã hết hàng.";
                            continue; // Bỏ qua đơn hàng này, tiếp tục với đơn khác
                        }
                        order.Product.QuantityAvailable -= 1;
                    }
                }

                // Nếu đơn hàng được duyệt, tích điểm cho user và đánh dấu voucher đã sử dụng
                if ((statusToSet == "Đã duyệt" || statusToSet == "Approved") && 
                    (oldStatus != "Đã duyệt" && oldStatus != "Approved"))
                {
                    // Tích điểm cho user (ví dụ: 1 điểm cho mỗi 10,000 VNĐ)
                    var userMembership = await _context.UserMemberships
                        .Include(um => um.MembershipRank)
                        .FirstOrDefaultAsync(um => um.UserId == order.UserId);

                    if (userMembership != null)
                    {
                        // Tính điểm tích lũy (ví dụ: 1 điểm cho mỗi 10,000 VNĐ)
                        int pointsToAdd = (int)(order.TotalPrice / 10000);
                        userMembership.Points += pointsToAdd;
                        userMembership.UpdatedAt = DateTime.Now;

                        // Kiểm tra và nâng cấp rank nếu đủ điểm
                        var allRanks = await _context.MembershipRanks
                            .OrderByDescending(r => r.RequiredPoints)
                            .ToListAsync();

                        foreach (var rank in allRanks)
                        {
                            if (userMembership.Points >= rank.RequiredPoints)
                            {
                                if (userMembership.MembershipRankId != rank.Id)
                                {
                                    userMembership.MembershipRankId = rank.Id;
                                    userMembership.AchievedAt = DateTime.Now;
                                }
                                break;
                            }
                        }
                    }
                    else
                    {
                        // Tạo user membership mới nếu chưa có
                        var lowestRank = await _context.MembershipRanks
                            .OrderBy(r => r.RequiredPoints)
                            .FirstOrDefaultAsync();

                        if (lowestRank != null)
                        {
                            int pointsToAdd = (int)(order.TotalPrice / 10000);
                            userMembership = new UserMembership
                            {
                                UserId = order.UserId,
                                MembershipRankId = lowestRank.Id,
                                Points = pointsToAdd,
                                AchievedAt = DateTime.Now
                            };
                            _context.UserMemberships.Add(userMembership);
                        }
                    }
                }
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Manage));
        }

        [Authorize]
        public async Task<IActionResult> Cancel(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var order = await _context.RentalOrders
                .Include(o => o.Product)
                .FirstOrDefaultAsync(o => o.Id == id && o.UserId == user.Id);

            if (order == null || order.Status != "Chờ xác nhận")
                return BadRequest("Không thể hủy đơn này.");

            order.Status = "Đã hủy";
            
            // Cộng lại số lượng sản phẩm khi hủy đơn
            if (order.Product != null)
            {
                order.Product.QuantityAvailable += 1;
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [Authorize]
        public async Task<IActionResult> CancelGroup(string groupId)
        {
            var user = await _userManager.GetUserAsync(User);
            var orders = await _context.RentalOrders
                .Include(o => o.Product)
                .Where(o => o.UserId == user.Id && 
                           o.CartOrderGroupId == groupId && 
                           o.Status == "Chờ xác nhận")
                .ToListAsync();

            if (!orders.Any())
                return BadRequest("Không tìm thấy đơn hàng để hủy.");

            foreach (var order in orders)
            {
                order.Status = "Đã hủy";
                
                // Cộng lại số lượng sản phẩm khi hủy đơn
                if (order.Product != null)
                {
                    order.Product.QuantityAvailable += 1;
                }
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> FindHistory(string keyword)
        {
            var user = await _userManager.GetUserAsync(User);
            var query = _context.RentalOrders
                .Include(o => o.Product)
                .Where(o => o.UserId == user.Id && (o.Status == "Đã duyệt" || o.Status == "Approved" || o.Status == "Đã hủy" || o.Status == "Canceled"));

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(o => o.Product.Name.Contains(keyword));
            }

            var orders = await query.OrderByDescending(o => o.Id).ToListAsync();
            
            // Nhóm các đơn hàng từ giỏ hàng (có cùng CartOrderGroupId)
            var groupedOrders = orders
                .GroupBy(o => !string.IsNullOrEmpty(o.CartOrderGroupId) ? o.CartOrderGroupId : $"single_{o.Id}") // Nhóm theo CartOrderGroupId, nếu null thì mỗi đơn là một nhóm
                .Select(g => new GroupedOrderViewModel
                {
                    GroupId = g.Key,
                    IsCartOrder = !string.IsNullOrEmpty(g.First().CartOrderGroupId), // Coi là cart order nếu có CartOrderGroupId
                    Orders = g.OrderByDescending(o => o.Id).ToList()
                })
                .OrderByDescending(g => g.Orders.First().Id)
                .ToList();
            
            ViewBag.GroupedOrders = groupedOrders;
            return View(orders);
        }

        // Admin: View all completed/canceled orders grouped by user
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AdminHistory(string keyword)
        {
            var query = _context.RentalOrders
                .Include(o => o.Product)
                .Include(o => o.User)
                .Where(o => o.Status == "Đã duyệt" || o.Status == "Approved" || o.Status == "Đã hủy" || o.Status == "Canceled");

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(o => o.Product.Name.Contains(keyword) || 
                                         o.User.UserName.Contains(keyword));
            }

            var orders = await query.OrderByDescending(o => o.Id).ToListAsync();
            
            // Group by user
            var groupedOrders = orders
                .GroupBy(o => new { o.UserId, o.User.UserName, o.User.Email })
                .Select(g => new AdminHistoryViewModel
                {
                    UserId = g.Key.UserId,
                    UserName = g.Key.UserName ?? "Unknown",
                    UserEmail = g.Key.Email ?? "",
                    Orders = g.ToList()
                })
                .ToList();

            return View(groupedOrders);
        }
    }
}