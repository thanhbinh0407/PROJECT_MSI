using Microsoft.AspNetCore.Identity;

namespace PROJECT_MSI.Models
{
    public class ApplicationUser : IdentityUser
    {
        // Bạn có thể thêm các thông tin mở rộng cho người dùng nếu muốn
        public string? FullName { get; set; }

        // (Không bắt buộc) Nếu bạn muốn có danh sách các đơn hàng người dùng đã thuê:
        public ICollection<RentalOrder>? RentalOrders { get; set; }

        // Thêm trường CreatedAt để lưu thời gian tạo người dùng
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}