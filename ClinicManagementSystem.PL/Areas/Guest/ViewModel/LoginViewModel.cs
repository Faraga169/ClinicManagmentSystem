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
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters long")]
        public string Password { get; set; } = null!;

        public bool RememberMe { get; set; }
    }
}
