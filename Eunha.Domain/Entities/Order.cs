using System;
using System.Collections.Generic;
using System.Text;

namespace Eunha.Domain.Entities
{
    public class Order
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
        public string ShippingAddress { get; set; } = "";
        public decimal Discount { get; set; }
        public decimal Total { get; set; }
        public string Status { get; set; } = "Placed";  
        public string PaymentStatus { get; set; } = "Pending";
        public string PaymentMethod { get; set; } = "";
        public string ReturnReason { get; set; } = "";
        public List<OrderItem> Items { get; set; } = new();
    }
  

}
