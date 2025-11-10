using System.ComponentModel.DataAnnotations;

namespace PROJECT_MSI.Models
{
    public class MembershipRank
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên rank là bắt buộc")]
        [StringLength(50, ErrorMessage = "Tên rank không được vượt quá 50 ký tự")]
        [Display(Name = "Tên Rank")]
        public string Name { get; set; } = string.Empty; // Vàng, Bạc, Đồng

        [Required(ErrorMessage = "Mức điểm cần thiết là bắt buộc")]
        [Range(0, int.MaxValue, ErrorMessage = "Mức điểm phải là số không âm")]
        [Display(Name = "Mức điểm cần thiết")]
        public int RequiredPoints { get; set; }

        [Required(ErrorMessage = "Phần trăm giảm giá là bắt buộc")]
        [Range(0, 100, ErrorMessage = "Phần trăm giảm giá phải từ 0 đến 100")]
        [Display(Name = "Phần trăm giảm giá (%)")]
        public decimal DiscountPercentage { get; set; }

        [Display(Name = "Mô tả")]
        public string? Description { get; set; }

        [Display(Name = "Màu huy hiệu")]
        [StringLength(7, ErrorMessage = "Màu phải là mã hex (ví dụ: #FFD700)")]
        public string BadgeColor { get; set; } = "#667eea"; // Màu mặc định

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }

        // Navigation property
        public ICollection<UserMembership>? UserMemberships { get; set; }
    }
}

