using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Eunha.Applications.DTOs
{
    public class ProductCreateDto
    {
        [Required]
        public string Name { get; set; } = "";

        [Required]
        public string Description { get; set; } = "";
        [Range(0,100000)]
        [Required]
        public decimal Price { get; set; }

        [Required]
        public string ImageUrl { get; set; } = "";


        [Required]
        public int CategoryId { get; set; }
    }
}
