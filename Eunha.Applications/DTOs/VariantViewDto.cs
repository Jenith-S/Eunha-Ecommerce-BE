using System;
using System.Collections.Generic;
using System.Text;

namespace Eunha.Applications.DTOs
{
    public class VariantViewDto
    {
        public int Id { get; set; }
        public string Size { get; set; } = "";
        public string Color { get; set; } = "";
        public int Stock { get; set; }
    }
}
