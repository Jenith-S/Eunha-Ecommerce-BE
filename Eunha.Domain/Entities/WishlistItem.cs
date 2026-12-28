using System;
using System.Collections.Generic;
using System.Text;

namespace Eunha.Domain.Entities
{
    public class Review
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int ProductId { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; } = "";
    }
}
