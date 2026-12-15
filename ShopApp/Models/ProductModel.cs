using Entity;
using System.ComponentModel.DataAnnotations;

namespace ShopApp.Models
{
    public class ProductModel
    {
        public int ProductId { get; set; }
        public string Name { get; set; }

        [Required(ErrorMessage = "Url is required.")]
        [StringLength(60, MinimumLength = 5, ErrorMessage = "Url must be between 5 and 60 characters long.")]
        public string Url { get; set; }

        public double? Price { get; set; }

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "Description must be between 5 and 100 characters long.")]

        public string Description { get; set; }

        public string ImageUrl { get; set; }
        public bool IsApproved { get; set; }
        public bool IsHome { get; set; }
        public List<Category> SelectedCategories { get; set; }
    }
}
