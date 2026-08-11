using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using ClinicManagementSystem.DAL.presistence.models;

namespace ClinicManagementSystem.BLL.DTOS.AppointmentDTOS
{
    public class EditAppointmentDTO
    {
        public int Id { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime AppointmentDate { get; set; } = DateTime.Now;

        [Display(Name = "Status")]
        public Status AppointmentStatus { get; set; } = Status.Pending;

        public int DoctorId { get; set; }

        public int PatientId { get; set; }

        public string? ReasonForVisit { get; set; } 

    }
}
