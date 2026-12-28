using System;
using System.Collections.Generic;
using System.Text;

namespace Eunha.Domain.Entities
{
    public class DashboardNumbers
    {
        public int Orders { get; set; }
        public decimal Sales { get; set; }
        public int Customers { get; set; }
        public int LowStock { get; set; }
    }
}
