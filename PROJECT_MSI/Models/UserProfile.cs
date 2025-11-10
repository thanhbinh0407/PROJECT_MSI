using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace PROJECT_MSI.Models
{
    public class UserProfile
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [ForeignKey("UserId")]
        public ApplicationUser? User { get; set; }

        [Display(Name = "Họ và tên")]
        public string? FullName { get; set; }

        [Display(Name = "Ngày sinh")]
        [DataType(DataType.Date)]
        public DateTime? DateOfBirth { get; set; }

        [Display(Name = "Số căn cước công dân / CMND")]
        [StringLength(20)]
        public string? IdentityCardNumber { get; set; }

        [Display(Name = "Ngày cấp căn cước")]
        [DataType(DataType.Date)]
        public DateTime? IdentityCardIssueDate { get; set; }

        [Display(Name = "Nơi cấp căn cước")]
        [StringLength(200)]
        public string? IdentityCardIssuePlace { get; set; }

        [Display(Name = "Địa chỉ thường trú")]
        [StringLength(500)]
        public string? PermanentAddress { get; set; }

        [Display(Name = "Địa chỉ hiện tại")]
        [StringLength(500)]
        public string? CurrentAddress { get; set; }

        [Display(Name = "Số điện thoại")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        [StringLength(20)]
        public string? PhoneNumber { get; set; }

        [Display(Name = "Email liên hệ")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [StringLength(200)]
        public string? ContactEmail { get; set; }

        [Display(Name = "Giới tính")]
        public string? Gender { get; set; }

        [Display(Name = "Nghề nghiệp")]
        [StringLength(100)]
        public string? Occupation { get; set; }

        [Display(Name = "Ghi chú")]
        [StringLength(1000)]
        public string? Notes { get; set; }

        [Display(Name = "Trạng thái xác nhận")]
        public string VerificationStatus { get; set; } = "Chờ xác nhận"; // Chờ xác nhận, Đã xác nhận, Từ chối

        [Display(Name = "Ghi chú xác nhận")]
        [StringLength(500)]
        public string? VerificationNotes { get; set; }

        [Display(Name = "Người xác nhận")]
        public string? VerifiedBy { get; set; }

        [Display(Name = "Ngày xác nhận")]
        [DataType(DataType.DateTime)]
        public DateTime? VerifiedAt { get; set; }

        [Display(Name = "Ngày tạo")]
        [DataType(DataType.DateTime)]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Display(Name = "Ngày cập nhật")]
        [DataType(DataType.DateTime)]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        [Display(Name = "Ảnh căn cước mặt trước")]
        public string? IdentityCardFrontImage { get; set; }

        [Display(Name = "Ảnh căn cước mặt sau")]
        public string? IdentityCardBackImage { get; set; }
    }
}

