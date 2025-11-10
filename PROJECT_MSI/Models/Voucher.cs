using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PROJECT_MSI.Models
{
    public class Voucher
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Mã voucher là bắt buộc")]
        [StringLength(50, ErrorMessage = "Mã voucher không được vượt quá 50 ký tự")]
        [Display(Name = "Mã Voucher")]
        public string Code { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tên voucher là bắt buộc")]
        [StringLength(200, ErrorMessage = "Tên voucher không được vượt quá 200 ký tự")]
        [Display(Name = "Tên Voucher")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Mô tả")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Loại giảm giá là bắt buộc")]
        [Display(Name = "Loại giảm giá")]
        public string DiscountType { get; set; } = "Percentage"; // Percentage hoặc FixedAmount

        [Required(ErrorMessage = "Giá trị giảm giá là bắt buộc")]
        [Range(0, double.MaxValue, ErrorMessage = "Giá trị giảm giá phải lớn hơn 0")]
        [Display(Name = "Giá trị giảm giá")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountValue { get; set; }

        [Display(Name = "Giảm giá tối đa")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? MaxDiscountAmount { get; set; } // Cho loại Percentage

        [Display(Name = "Đơn hàng tối thiểu")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? MinOrderAmount { get; set; }

        [Display(Name = "Vĩnh viễn")]
        public bool IsPermanent { get; set; } = false;

        [Display(Name = "Ngày bắt đầu")]
        public DateTime? ValidFrom { get; set; }

        [Display(Name = "Ngày kết thúc")]
        public DateTime? ValidTo { get; set; }

        [Display(Name = "Số lượng voucher")]
        [Range(0, int.MaxValue, ErrorMessage = "Số lượng phải là số không âm")]
        public int? Quantity { get; set; } // null = không giới hạn

        [Display(Name = "Số lượng đã sử dụng")]
        public int UsedCount { get; set; } = 0;

        [Display(Name = "Trạng thái")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Ngày tạo")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public string? CreatedBy { get; set; } // Admin ID

        [ForeignKey("CreatedBy")]
        public ApplicationUser? CreatedByUser { get; set; }

        // Navigation property
        public ICollection<UserVoucher>? UserVouchers { get; set; }
    }
}


