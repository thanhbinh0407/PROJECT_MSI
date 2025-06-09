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

        public string? Status { get; set; } = "Chờ xác nhận"; // hoặc đã duyệt/hủy/giao thành công
    }
}
