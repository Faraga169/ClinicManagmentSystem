using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ClinicManagementSystem.DAL.presistence.models
{
    public class MedicalRecord:BaseEntity<int>
    {

        [Required(ErrorMessage ="Diagnose is required to write")]
        public string Diagnosis { get; set; } = null!;

        [Required(ErrorMessage = "Prescription is required to write")]
        public string Prescription { get; set; } = null!;


        [DataType(DataType.DateTime)]
        public DateTime CreatedAt { get; set; }

        /*Navigation property*/
        public virtual Appointment? Appointment { get; set; }

        /*Foreign key*/
        [ForeignKey(nameof(Appointment))]
        public int AppointmentId { get; set; }

    }
}
