using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ClinicManagementSystem.DAL.presistence.models
{
    public enum Gender { 
    
        Male=1,
        Female
    }
    public class Patient:BaseEntity<int>
    {

        [Required(ErrorMessage = "Patient Name is Required")]
        [MinLength(3, ErrorMessage = "Patient Name length at lest must be 3 characters")]
        public string FullName { get; set; } = null!;

        [DataType(DataType.PhoneNumber)]
        [Required(ErrorMessage ="Phone Number is Required")]
        [PhoneVerify]
        public string PhoneNumber { get; set; } = null!;


        [DataType(DataType.Date)]
        public DateOnly DateofBirth { get; set; }

        public Gender Gender { get; set; }


        /*Navigation property*/

        public ICollection<Appointment> Appointments { get; set; } = new HashSet<Appointment>();

        public User? User { get; set; }

        /*Foreign key*/
        public string? UserId { get; set; }


    }
}
