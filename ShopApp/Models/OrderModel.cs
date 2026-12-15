using System.ComponentModel.DataAnnotations;

namespace ShopApp.Models
{
    public class OrderModel
    {
        [Required]
        public string Firstname { get; set; }
        [Required]
        public string Lastname { get; set; }
        [Required]
        public string Address { get; set; }
        [Required]
        public string City { get; set; }
        [Required]
        [RegularExpression(@"^\+?[0-9 ]{10,20}$", ErrorMessage = "Enter a valid phone number, for example +905350000000")]
        public string Phone { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        [Display(Name = "Name on card")]
        public string CardHolderName { get; set; }
        [Required]
        [Display(Name = "Card number")]
        [RegularExpression(@"^[0-9 ]{13,23}$", ErrorMessage = "Enter a valid card number")]
        public string CardNumber { get; set; }
        [Required]
        [Display(Name = "Month")]
        [RegularExpression(@"^(0?[1-9]|1[0-2])$", ErrorMessage = "The month must be between 1 and 12")]
        public string ExpirationMonth { get; set; }
        [Required]
        [Display(Name = "Year")]
        [RegularExpression(@"^20[0-9]{2}$", ErrorMessage = "Enter the year with 4 digits, for example 2030")]
        public string ExpirationYear { get; set; }
        [Required]
        [Display(Name = "CVC")]
        [RegularExpression(@"^[0-9]{3,4}$", ErrorMessage = "The CVC has 3 or 4 digits")]
        public string Cvc { get; set; }
        public CartModel CartModel { get; set; }
    }
}
