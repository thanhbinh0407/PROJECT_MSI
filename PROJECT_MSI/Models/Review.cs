using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace PROJECT_MSI.Models
{
    public class Review
    {
        public int Id { get; set; }

        [Required]
        public int ProductId { get; set; }
        public Product? Product { get; set; }

        [Required]
        public string UserId { get; set; } = default!;
        public ApplicationUser? User { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; }

        [StringLength(500)]
        public string? Comment { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int Likes { get; set; } = 0; // Số lượt thích
        public int Dislikes { get; set; } = 0; // Số lượt không thích

        public virtual ICollection<ReviewInteraction> Interactions { get; set; } = new List<ReviewInteraction>();
    }
}