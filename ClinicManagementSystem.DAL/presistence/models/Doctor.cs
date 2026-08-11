using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ClinicManagementSystem.DAL.presistence.models
{
  
    public enum AvaliableDays
    {
        Sunday = 1,   // 0000001
        Monday = 2,   // 0000010
        Tuesday = 4,   // 0000100
        Wednesday = 8,   // 0001000
        Thrusday = 16,  // 0010000
        Friday = 32,  // 0100000
        Saturday = 64   // 1000000
    }
    public class Doctor:BaseEntity<int>
    {

        [Required(ErrorMessage ="Doctor Name is Required")]
        [MinLength(3,ErrorMessage ="Doctor Name length at lest must be 3 characters")]
        public string FullName { get; set; } = null!;

        [Required(ErrorMessage ="Doctor Specialty is Required")]
        public string Specialty { get; set; } = null!;

        [Required(ErrorMessage ="Doctor price is Required")]
        [DataType(DataType.Currency)]
        public decimal  Price{ get; set; }

        public string AvaliableDays { get; set; } = null!;

        public string? ImageUrl { get; set; } = null!;

       public TimeSpan StartHour { get; set; }

       public TimeSpan EndHour { get; set; }




        /*Navigation property*/

        public virtual ICollection<Appointment> Appointments { get; set; } = new HashSet<Appointment>();

        public virtual User? User { get; set; }

        /*Foreign key*/
        public string? UserId { get; set; }


    }
}
