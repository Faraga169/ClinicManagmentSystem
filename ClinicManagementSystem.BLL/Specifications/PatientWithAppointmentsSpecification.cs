using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using ClinicManagementSystem.DAL.presistence.models;
using ClinicManagementSystem.DAL.Specification;

namespace ClinicManagementSystem.BLL.Specifications
{
    public class PatientWithAppointmentsSpecification:BaseSpecification<int,Patient>
    {
        public PatientWithAppointmentsSpecification():base(p => true)
        {
            AddInclude(p => p.Appointments);
        }

       
        public PatientWithAppointmentsSpecification(int id) : base(p => p.Id == id)
        {
            AddInclude(p => p.Appointments);
        }
    }
}
