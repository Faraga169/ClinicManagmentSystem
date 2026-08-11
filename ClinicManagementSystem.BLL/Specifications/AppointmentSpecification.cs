using System;
using System.Collections.Generic;
using System.Text;
using ClinicManagementSystem.BLL.DTOS;
using ClinicManagementSystem.DAL.presistence.models;
using ClinicManagementSystem.DAL.Specification;

namespace ClinicManagementSystem.BLL.Specifications
{
    public class AppointmentSpecification:BaseSpecification<int,Appointment>
    {
        public AppointmentSpecification():base(p=>true)
        {
            ApplyDefaultIncludes();
        }

        public AppointmentSpecification(int id) : base(p =>p.Id==id)
        {
            ApplyDefaultIncludes();
        }

        public AppointmentSpecification(DateTime? AppointmentDate,int? doctorId,int? patientId) :base(p => (p.AppointmentDate == AppointmentDate && p.DoctorId == doctorId && p.AppointmentStatus != Status.Cancelled)||(p.AppointmentDate == AppointmentDate && p.PatientId == patientId && p.AppointmentStatus != Status.Cancelled))
        {
            ApplyDefaultIncludes();
        }

       
        private void ApplyDefaultIncludes()
        {
            AddInclude(p => p.Doctor);
            AddInclude(p => p.Patient);
        }
    }
}
