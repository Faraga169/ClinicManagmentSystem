using System;
using System.Collections.Generic;
using System.Text;
using ClinicManagementSystem.DAL.presistence.models;
using ClinicManagementSystem.DAL.Specification;

namespace ClinicManagementSystem.BLL.Specifications
{
    public class DoctorWithAppointmentsSpecification:BaseSpecification<int,Doctor>
    {

        public DoctorWithAppointmentsSpecification() : base(p => true)
        {
            AddInclude(p => p.Appointments);
        }
        public DoctorWithAppointmentsSpecification(int id):base(p=>p.Id==id)
        {
            
        }

      
    }
}
