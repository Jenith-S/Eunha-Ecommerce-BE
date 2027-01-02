using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Eunha.Applications.DTOs
{
    public class CategoryDto
    {
        [Required]
        public string Name { get; set; } = "";
    }
}
