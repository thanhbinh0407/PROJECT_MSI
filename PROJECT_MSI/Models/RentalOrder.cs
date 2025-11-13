using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using PROJECT_MSI.Models;


namespace PROJECT_MSI.Models
{
    public class RentalOrder
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } // Liên kết tới bảng AspNetUsers

        [ForeignKey("UserId")]
        public ApplicationUser? User { get; set; }

        [Required]
        public int ProductId { get; set; }

        [ForeignKey("ProductId")]
        public Product? Product { get; set; }

        [Required]
        public DateTime RentalDate { get; set; }

        [Required]
        public DateTime ReturnDate { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal TotalPrice { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        [Display(Name = "Giá gốc")]
        public decimal OriginalPrice { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        [Display(Name = "Giảm giá từ Rank (%)")]
        public decimal MembershipDiscount { get; set; } = 0;

        [Column(TypeName = "decimal(18,4)")]
        [Display(Name = "Giảm giá từ Voucher")]
        public decimal VoucherDiscount { get; set; } = 0;

        [Display(Name = "Voucher đã sử dụng")]
        public int? UsedVoucherId { get; set; }

        public string? Status { get; set; } = "Chờ xác nhận"; // hoặc đã duyệt/hủy/giao thành công

        [Required(ErrorMessage = "Địa chỉ không được để trống")]
        [Display(Name = "Địa chỉ giao hàng")]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "Số điện thoại không được để trống")]
        [Display(Name = "Số điện thoại")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Display(Name = "Đồng ý với điều khoản của shop")]
        public bool TermsAccepted { get; set; } = false;

        [Display(Name = "Nhóm đơn hàng giỏ hàng")]
        public string? CartOrderGroupId { get; set; } // Để nhóm các đơn hàng từ cùng một lần thanh toán giỏ hàng
    }
}
