using System.ComponentModel.DataAnnotations;

namespace TaskMVC.ViewModel
{
    public class RegisterViewModel
    {
        [Display(Name = "First Name")]
        [MaxLength(40, ErrorMessage = "First Name is required")]
        public string FName { get; set; }

        [MaxLength(40, ErrorMessage = "Last Name is required")]
        [Display(Name = "Last Name")]
        public string LName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; }
    }
}
