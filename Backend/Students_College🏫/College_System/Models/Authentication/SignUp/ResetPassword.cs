using System.ComponentModel.DataAnnotations;

namespace College_System.Models.Authentication.SignUp
{
    public class ResetPassword
    {
        [Required]
        public string password { get; set; } = null;

        [Compare ("password",ErrorMessage ="The password and confirmation password do not match")]
        public string ConfirmPassword { get;set; }

        public string Email { get; set; } = null;

        public string Token { get; set; } = null;
    }
}
