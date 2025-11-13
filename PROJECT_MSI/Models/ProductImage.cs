using System.ComponentModel.DataAnnotations;

namespace PROJECT_MSI.Models
{
    public class ProductImage
    {
        public int Id { get; set; }

        [Required]
        public int ProductId { get; set; }
        public Product? Product { get; set; }

        [Required]
        public string ImagePath { get; set; } = default!;

        public bool IsPrimary { get; set; } = false; // Ảnh đại diện

        public int DisplayOrder { get; set; } = 0; // Thứ tự hiển thị

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}

