using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ClinicManagementSystem.DAL.presistence.models
{
    public enum Status {

        Pending=1 ,

         Approved,

          Cancelled,

          Completed
    }
    public class Appointment:BaseEntity<int>
    {
        [DataType(DataType.DateTime)]
        public DateTime AppointmentDate { get; set; }


        [Display(Name ="Status")]
        public Status AppointmentStatus { get; set; }


        /*Navigation property*/

        public virtual Doctor? Doctor{ get; set; }

        public virtual Patient? Patient{ get; set; }

        public virtual MedicalRecord? MedicalRecord { get; set; }

        public string ReasonForVisit { get; set; } = null!;

        /*Foreign keys*/

        [ForeignKey(nameof(Doctor))]
        public int DoctorId { get; set; }

        [ForeignKey(nameof(Patient))]
        public int PatientId { get; set; }

    

    }
}
