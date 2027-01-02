using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Eunha.Applications.DTOs
{
    public class VariantDto
    {
        [Required]
        public string Size { get; set; } = "";
        [Required]
        public string Color { get; set; } = "";
        [Required]
        public int Stock { get; set; }
    }
}
