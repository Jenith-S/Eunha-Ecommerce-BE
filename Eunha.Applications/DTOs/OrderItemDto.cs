using System;
using System.Collections.Generic;
using System.Text;

namespace Eunha.Applications.DTOs
{
    public class OrderItemDto
    {
        public string ProductName { get; set; } = "";
        public decimal UnitPrice { get; set; }
        public int Quantity{ get; set; }

    }
}
