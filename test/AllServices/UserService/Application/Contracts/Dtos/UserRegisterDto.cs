using System.ComponentModel.DataAnnotations;

namespace test.AllServices.UserService.Application.Contracts.Dtos
{
    public class UserRegisterDto
    {
        [Required(ErrorMessage = "Password is required")]
        [StringLength(50, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters long")]
        public string Password { get; set; }
        [Required(ErrorMessage = "Confirm Password is required")]
        [Compare("Password", ErrorMessage = "Password and repassword must match")]
        public string repassword { get; set; }
        [Required(ErrorMessage = "firstname is required")]
        public string firstname { get; set; }
        [Required(ErrorMessage = "lastname is required")]
        public string lastname { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string email { get; set; }
        [Required(ErrorMessage = "phone number is requiered")]
        public string PhoneNumber { get; set; }
        public bool isAdmin { get; set; }
        public bool isContentProducer { get; set; }
        public bool isCompany { get; set; }
    }
}
