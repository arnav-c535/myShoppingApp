using System.ComponentModel.DataAnnotations;
using myShoppingApp.Models;

namespace myShoppingApp.ViewModels
{
    public class ProductVM
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Brand { get; set; }

        [Required]
        [Range(0.01, 999999)]
        public decimal Price { get; set; }

        [Required]
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        // For file upload
        public IFormFile? ImageFile { get; set; }
    }
}
