using Microsoft.EntityFrameworkCore;

namespace PROJECT_MSI.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        [Precision(18, 2)] // chính xác đến 2 chữ số thập phân
        public decimal PricePerDay { get; set; }
        public int QuantityAvailable { get; set; }
        public string Status { get; set; }  // Available, Rented, etc.
        public string ImageUrl { get; set; }

        public int CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}

