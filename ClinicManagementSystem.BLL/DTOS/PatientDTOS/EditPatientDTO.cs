using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using ClinicManagementSystem.DAL.presistence.models;

namespace ClinicManagementSystem.BLL.DTOS.PatientDTOS
{
    public class EditPatientDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Patient Name is Required")]
        [MinLength(3, ErrorMessage = "Patient Name length at lest must be 3 characters")]
        public string FullName { get; set; } = null!;

        [DataType(DataType.PhoneNumber)]
        [Required(ErrorMessage = "Phone Number is Required")]
        [PhoneVerify]
        public string PhoneNumber { get; set; } = null!;


        [DataType(DataType.Date)]
        public DateOnly DateofBirth { get; set; }

        public Gender Gender { get; set; }

        public string? UserId { get; set; }
    }
}
