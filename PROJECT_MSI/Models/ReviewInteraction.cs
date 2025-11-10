using System;
using System.ComponentModel.DataAnnotations;

namespace PROJECT_MSI.Models
{
    public class ReviewInteraction
    {
        public int Id { get; set; }

        [Required]
        public int ReviewId { get; set; }
        public Review? Review { get; set; }

        [Required]
        public string UserId { get; set; } = default!;
        public ApplicationUser? User { get; set; }

        [Required]
        public string Action { get; set; } = default!; // "Like" hoặc "Dislike"

        public DateTime InteractedAt { get; set; } = DateTime.Now;
    }
}