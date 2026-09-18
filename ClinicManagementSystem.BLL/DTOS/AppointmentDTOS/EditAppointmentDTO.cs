using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using ClinicManagementSystem.DAL.presistence.models;

namespace ClinicManagementSystem.BLL.DTOS.AppointmentDTOS
{
    public class EditAppointmentDTO
    {
        [Required(ErrorMessage = "Appointment ID is required")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Appointment date is required")]
        [DataType(DataType.DateTime)]
        public DateTime AppointmentDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Appointment status is required")]
        [Display(Name = "Status")]
        public Status AppointmentStatus { get; set; } = Status.Pending;

        [Required(ErrorMessage = "Doctor ID is required")]
        public int DoctorId { get; set; }

        [Required(ErrorMessage = "Patient ID is required")]
        public int PatientId { get; set; }

        public string? ReasonForVisit { get; set; }
    }
}
