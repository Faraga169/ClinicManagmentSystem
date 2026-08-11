using System;
using System.Collections.Generic;
using System.Text;
using ClinicManagementSystem.DAL.presistence.models;
using ClinicManagementSystem.DAL.Specification;

namespace ClinicManagementSystem.BLL.Specifications
{
    public class MedicalSpecification:BaseSpecification<int, MedicalRecord>
    {
        public MedicalSpecification() : base(p => true)
        {
            ApplyDefaultIncludes();
        }
        public MedicalSpecification(int id) : base(p => p.Id == id)
        {
            ApplyDefaultIncludes();
        }

        private void ApplyDefaultIncludes()
        {

            AddInclude(p => p.Appointment.Doctor);
            AddInclude(p => p.Appointment.Patient);
        }
    }
}
