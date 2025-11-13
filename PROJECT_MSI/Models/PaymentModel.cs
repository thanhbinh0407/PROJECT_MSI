namespace PROJECT_MSI.Models
{
    public class PaymentModel
    {
        public string QRCodeImage { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; }

        // Liên kết đến đơn hàng thuê (nếu có)
        public int? RentalOrderId { get; set; }
        public RentalOrder? RentalOrder { get; set; }

        public string? PaymentStatus { get; set; } // Ví dụ: "Pending", "Completed"
    }
}