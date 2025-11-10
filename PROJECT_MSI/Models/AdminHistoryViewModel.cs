using System.Collections.Generic;

namespace PROJECT_MSI.Models
{
    public class AdminHistoryViewModel
    {
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;
        public List<RentalOrder> Orders { get; set; } = new List<RentalOrder>();
    }
}


