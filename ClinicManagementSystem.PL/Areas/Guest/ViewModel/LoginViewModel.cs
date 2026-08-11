using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ClinicManagementSystem.PL.Areas.Guest.ViewModel
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Full Name is Required")]
        [DisplayName("UserName")]
        public string FullName { get; set; } = null!;


        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Password is Required")]
        [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d)(?=.*[^A-Za-z0-9]).{6,}$", ErrorMessage = "Password must be at least 6 characters long and contain at least one letter, one number, and one special character.")]
        public string Password { get; set; } = null!;

        public bool RememberMe { get; set; }
    }
}
