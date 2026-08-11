using System;
using System.Collections.Generic;
using System.Text;
using ClinicManagementSystem.BLL.DTOS.DoctorDTOS;
using ClinicManagementSystem.BLL.DTOS.PatientDTOS;
using ClinicManagementSystem.DAL.presistence.models;

namespace ClinicManagementSystem.BLL.DTOS.AppointmentDTOS
{
    public class GetAppointmentDetailsDTO
    {
        public int Id { get; set; }

        public DateTime AppointmentDate { get; set; } = DateTime.Now;


        public Status AppointmentStatus { get; set; } = Status.Pending;


        public string FullName { get; set; } = null!;

        public string DoctorName { get; set; } = null!;
        public string DoctorSpecialty { get; set; } = null!;

        public int DoctorId { get; set; }

        public int PatientId { get; set; }

        public string ReasonForVisit { get; set; } = null!;
    }
}
