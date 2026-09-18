using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using ClinicManagementSystem.DAL.presistence.models;

namespace ClinicManagementSystem.PL.Areas.Guest.ViewModel
{
    public class SignUpViewModel
    {
        [Required(ErrorMessage = "Full Name is Required")]
        [DisplayName("UserName")]
        public string FullName { get; set; } = null!;

        [PhoneVerify]
        [Phone]
        [Required(ErrorMessage ="Phone Number is Required")]
        public string PhoneNumber { get; set; } = null!;

        public Gender Gender { get; set; }

        [DataType(DataType.Date)]
        [Required(ErrorMessage ="Date of Birth Required")]
        public DateOnly DateofBirth { get; set; }

        [DataType(DataType.Password)]
        [Required(ErrorMessage ="Password is Required")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters long")]
        public string Password { get; set; } = null!;

        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage ="Confirm Password must be same of password")]
        public string ConfirmPassword { get; set; } = null!;
    }
}
