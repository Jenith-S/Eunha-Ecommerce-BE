using System;
using System.Collections.Generic;
using System.Text;

namespace Eunha.Domain.Entities
{
    public class Coupen
    {
        public int Id { get; set; }
        public string Code { get; set; } = "";
        public int Percent { get; set; }
        public DateTime ExpiresOn { get; set; }
    }
}
