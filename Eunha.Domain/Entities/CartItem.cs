using System;
using System.Collections.Generic;
using System.Text;

namespace Eunha.Domain.Entities
{
    public class CartItem
    { 
        public int Id { get; set; }
        public int UserId { get; set; }
        public int ProductVariantId { get; set; }
        public ProductVariant? ProductVariant { get; set; }
        public int Quantity { get; set; }
    }
}
