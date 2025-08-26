using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace ABC.Web.Models
{
    public class ProductCreateVm
    {
        [Required] public string Name { get; set; } = "";
        [Required] public string Sku { get; set; } = "";
        [Required] public decimal Price { get; set; }
        public IFormFile? Image { get; set; }
    }
}
