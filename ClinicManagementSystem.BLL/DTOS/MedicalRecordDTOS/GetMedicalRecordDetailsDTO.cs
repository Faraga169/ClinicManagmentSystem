using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ClinicManagementSystem.BLL.DTOS.MedicalRecordDTOS
{
    public class GetMedicalRecordDetailsDTO
    {
        public int ID { get; set; }

      
        public string Diagnosis { get; set; } = null!;

      
        public string Prescription { get; set; } = null!;


      
        public DateTime CreatedAt { get; set; }




        public int AppointmentId { get; set; }

        //public int PatientId { get; set; }
        //public int DoctorId { get; set; }

        public string PatientName { get; set; } = null!;
        public string DoctorName { get; set; } = null!;
    }
}
