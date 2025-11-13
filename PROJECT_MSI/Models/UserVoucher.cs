using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PROJECT_MSI.Models
{
    public class UserVoucher
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [ForeignKey("UserId")]
        public ApplicationUser? User { get; set; }

        [Required]
        public int VoucherId { get; set; }

        [ForeignKey("VoucherId")]
        public Voucher? Voucher { get; set; }

        [Display(Name = "Đã sử dụng")]
        public bool IsUsed { get; set; } = false;

        [Display(Name = "Ngày sử dụng")]
        public DateTime? UsedAt { get; set; }

        [Display(Name = "Ngày nhận")]
        public DateTime ReceivedAt { get; set; } = DateTime.Now;

        [Display(Name = "ID đơn hàng sử dụng")]
        public int? RentalOrderId { get; set; }

        [ForeignKey("RentalOrderId")]
        public RentalOrder? RentalOrder { get; set; }
    }
}


