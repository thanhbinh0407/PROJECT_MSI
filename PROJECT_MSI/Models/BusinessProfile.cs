using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace PROJECT_MSI.Models
{
    public class BusinessProfile
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [ForeignKey("UserId")]
        public ApplicationUser? User { get; set; }

        [Display(Name = "Tên doanh nghiệp")]
        [Required(ErrorMessage = "Tên doanh nghiệp là bắt buộc")]
        [StringLength(200)]
        public string CompanyName { get; set; } = string.Empty;

        [Display(Name = "Mã số thuế")]
        [Required(ErrorMessage = "Mã số thuế là bắt buộc")]
        [StringLength(20)]
        public string TaxCode { get; set; } = string.Empty;

        [Display(Name = "Địa chỉ trụ sở chính")]
        [Required(ErrorMessage = "Địa chỉ trụ sở chính là bắt buộc")]
        [StringLength(500)]
        public string HeadOfficeAddress { get; set; } = string.Empty;

        [Display(Name = "Số điện thoại")]
        [Required(ErrorMessage = "Số điện thoại là bắt buộc")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        [StringLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;

        [Display(Name = "Email liên hệ")]
        [Required(ErrorMessage = "Email liên hệ là bắt buộc")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [StringLength(200)]
        public string ContactEmail { get; set; } = string.Empty;

        [Display(Name = "Người đại diện pháp luật")]
        [Required(ErrorMessage = "Người đại diện pháp luật là bắt buộc")]
        [StringLength(100)]
        public string LegalRepresentative { get; set; } = string.Empty;

        [Display(Name = "Chức vụ người đại diện")]
        [StringLength(100)]
        public string? RepresentativePosition { get; set; }

        [Display(Name = "Số điện thoại người đại diện")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        [StringLength(20)]
        public string? RepresentativePhone { get; set; }

        [Display(Name = "Email người đại diện")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [StringLength(200)]
        public string? RepresentativeEmail { get; set; }

        [Display(Name = "Lĩnh vực hoạt động")]
        [StringLength(200)]
        public string? BusinessField { get; set; }

        [Display(Name = "Mô tả về doanh nghiệp")]
        [StringLength(1000)]
        public string? Description { get; set; }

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

        [Display(Name = "Giấy phép kinh doanh")]
        public string? BusinessLicenseImage { get; set; }

        [Display(Name = "Giấy chứng nhận đăng ký doanh nghiệp")]
        public string? BusinessRegistrationImage { get; set; }

        [Display(Name = "Ngày tạo")]
        [DataType(DataType.DateTime)]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Display(Name = "Ngày cập nhật")]
        [DataType(DataType.DateTime)]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}

