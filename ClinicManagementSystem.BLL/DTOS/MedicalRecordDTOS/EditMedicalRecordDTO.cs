using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ClinicManagementSystem.BLL.DTOS.MedicalRecordDTOS
{
    public class EditMedicalRecordDTO
    {
        [Required]
        public int Id { get; set; }

        [Required(ErrorMessage = "Diagnose is required to write")]
        public string Diagnosis { get; set; } = null!;

        [Required(ErrorMessage = "Prescription is required to write")]
        public string Prescription { get; set; } = null!;

        [DataType(DataType.DateTime)]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Required]
        public int AppointmentId { get; set; }
    }
}
