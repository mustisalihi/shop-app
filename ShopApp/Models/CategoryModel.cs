using Entity;
using System.ComponentModel.DataAnnotations;

namespace ShopApp.Models
{
    public class CategoryModel
    {
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        [StringLength(60, MinimumLength = 5, ErrorMessage = "Name must be between 5 and 60 characters long.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Url is required.")]
        [StringLength(60, MinimumLength = 5, ErrorMessage = "Url must be between 5 and 60 characters long.")]
        public string Url { get; set; }
        public List<Product> Products { get; set; }
    }
}
