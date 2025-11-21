using System.ComponentModel.DataAnnotations;

namespace Application_claims.ViewModels
{
    public class ChangePasswordViewModel
    {
        [Required(ErrorMessage = "Email Is Required")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password Is Required")]
        [StringLength(40, MinimumLength = 8, ErrorMessage = "The (0) must be at (2) and at max (1) characters long.")]
        [DataType(DataType.Password)]
        [Display(Name = "New Password")]
        [Compare("ConfirmNewPassword", ErrorMessage = "Password does not match.")]
        public string NewPassword { get; set; }
        [Required(ErrorMessage = "Confirm Password Is Required")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm new Password")]
        public string ConfirmNewPassword { get; set; }
    }
}
