using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.AspNetCore.Http;

namespace ClinicManagementSystem.BLL.DTOS.DoctorDTOS
{
    public class CreateDoctorDTO
    {

        [Required(ErrorMessage = "Doctor Name is Required")]
        [MinLength(3, ErrorMessage = "Doctor Name length at lest must be 3 characters")]
        public string FullName { get; set; } = null!;

        [Required(ErrorMessage = "Doctor Password is Required")]
        [DataType(DataType.Password)]
        [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d)(?=.*[^A-Za-z0-9]).{6,}$", ErrorMessage = "Password must be at least 6 characters long and contain at least one letter, one number, and one special character.")]
        public string Password { get; set; } = null!;

        [Required(ErrorMessage = "Doctor Specialty is Required")]
        public string Specialty { get; set; } = null!;

        [Required(ErrorMessage = "Doctor price is Required")]
        [DataType(DataType.Currency)]
        [DisplayName("ConsultationFee")]
        public decimal Price { get; set; }

        public List<string> AvaliableDays { get; set; } = new List<string>();

        public IFormFile? Image { get; set; }

        [Required(ErrorMessage = "Starting Working hour is required")]
        [DisplayName("Working From (Shift Start)")]
        public TimeSpan StartHour { get; set; }

        [Required(ErrorMessage = "End Working hour is required")]
        [DisplayName("Working To (Shift End)")]
        public TimeSpan EndHour { get; set; }

    }
}
