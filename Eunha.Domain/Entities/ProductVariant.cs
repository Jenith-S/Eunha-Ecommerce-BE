using System;
using System.Collections.Generic;
using System.Text;

namespace Eunha.Domain.Entities
{
    public class ProductVariant
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public Product? Product { get; set; }
        public string Size { get; set; } = "";
        public string Color { get; set; } = "";
        public int Stock { get; set; }
    }
}
