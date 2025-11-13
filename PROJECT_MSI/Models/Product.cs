using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace PROJECT_MSI.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên sản phẩm là bắt buộc")]
        [StringLength(100, ErrorMessage = "Tên sản phẩm không được vượt quá 100 ký tự")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Giá thuê/ngày là bắt buộc")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Giá thuê/ngày phải lớn hơn 0")]
        public decimal PricePerDay { get; set; }

        public string? Description { get; set; }

        [Required(ErrorMessage = "Số lượng sẵn có là bắt buộc")]
        [Range(0, int.MaxValue, ErrorMessage = "Số lượng sẵn có phải là số không âm")]
        public int QuantityAvailable { get; set; }

        public string? Status { get; set; }

        public string? ImagePath { get; set; } // Đường dẫn đến ảnh sản phẩm (tùy chọn)

        [Required(ErrorMessage = "Danh mục là bắt buộc")]
        public int CategoryId { get; set; }

        public Category? Category { get; set; }

        public List<Review>? Reviews { get; set; } // Quan hệ 1-nhiều với Review
        public List<ProductImage>? ProductImages { get; set; } // Quan hệ 1-nhiều với ProductImage
    }
}