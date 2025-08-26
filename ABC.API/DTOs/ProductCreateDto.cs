using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace ABC.API.Dtos
{
    public class ProductCreateDto
    {
        [Required, StringLength(200)]
        public string Name { get; set; } = "";

        [Required, StringLength(50)]
        public string Sku { get; set; } = "";

        [Range(0, 100000)]
        public decimal Price { get; set; }

        [Required]
        public IFormFile Image { get; set; } = null!;
    }
}

