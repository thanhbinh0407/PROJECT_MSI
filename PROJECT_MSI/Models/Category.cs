using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PROJECT_MSI.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên danh mục là bắt buộc.")]
        [StringLength(100, ErrorMessage = "Tên danh mục không được vượt quá 100 ký tự.")]
        public string Name { get; set; }

        // Đường dẫn đến ảnh đại diện của danh mục (tùy chọn)
        public string? ImagePath { get; set; }

        // Danh sách sản phẩm thuộc danh mục này (nối quan hệ 1-nhiều)
        public List<Product>? Products { get; set; }
    }
}
