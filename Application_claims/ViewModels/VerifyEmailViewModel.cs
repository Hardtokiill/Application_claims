using System.ComponentModel.DataAnnotations;

namespace Application_claims.ViewModels
{
    public class VerifyEmailViewModel
    {
        [Required(ErrorMessage = "Email Is Required")]
        [EmailAddress]
        public string Email { get; set; }

    }
}
