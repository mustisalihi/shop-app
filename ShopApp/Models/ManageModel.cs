using System.ComponentModel.DataAnnotations;

namespace ShopApp.Models
{
    public class ManageModel
    {
        public ProfileModel Profile { get; set; } = new ProfileModel();
        public ChangePasswordModel Password { get; set; } = new ChangePasswordModel();
    }
    public class ProfileModel
    {
        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
    }
    public class ChangePasswordModel
    {
        [Required]
        [DataType(DataType.Password)]
        public string CurrentPassword { get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string NewPassword { get; set; }
        [Required]
        [DataType(DataType.Password)]
        [Compare("NewPassword")]
        public string ConfirmPassword { get; set; }
    }
}
