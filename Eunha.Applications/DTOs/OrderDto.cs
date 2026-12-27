using System;
using System.Collections.Generic;
using System.Text;

namespace Eunha.Applications.DTOs
{
    public class OrderDto
    {
        public int Id { get; set; }
        public DateTime CreatedOn { get; set; }
        public decimal Discount { get; set; }
        public decimal Total { get; set; }
        public string Status { get; set; } = "";
        public string PaymentStatus { get; set; } = "";
        public List<OrderItemDto> Items { get; set; } = new();

    }
}
