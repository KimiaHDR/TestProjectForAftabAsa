using System.ComponentModel.DataAnnotations;

namespace test.AllServices.UserService.Application.Contracts.Dtos
{
    public class SetPasswordDto
    {
        [Required(ErrorMessage = "Password is required")]

        public string Password { get; set; }
        [Required(ErrorMessage = "Repassword is required")]
        [Compare("Password", ErrorMessage = "Password and repassword must match")]
        public string Repassword { get; set; }
    }
}
