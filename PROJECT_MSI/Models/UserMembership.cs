using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PROJECT_MSI.Models
{
    public class UserMembership
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [ForeignKey("UserId")]
        public ApplicationUser? User { get; set; }

        [Required]
        public int MembershipRankId { get; set; }

        [ForeignKey("MembershipRankId")]
        public MembershipRank? MembershipRank { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Điểm tích lũy phải là số không âm")]
        [Display(Name = "Điểm tích lũy")]
        public int Points { get; set; } = 0;

        [Display(Name = "Ngày reset gần nhất")]
        public DateTime? LastResetAt { get; set; }

        [Display(Name = "Ngày đạt rank")]
        public DateTime AchievedAt { get; set; } = DateTime.Now;

        [Display(Name = "Ngày cập nhật")]
        public DateTime? UpdatedAt { get; set; }
    }
}


