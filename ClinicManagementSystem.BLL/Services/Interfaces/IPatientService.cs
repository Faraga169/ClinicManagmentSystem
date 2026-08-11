using System;
using System.Collections.Generic;
using System.Text;
using ClinicManagementSystem.BLL.DTOS;
using ClinicManagementSystem.BLL.DTOS.PatientDTOS;
using ClinicManagementSystem.DAL.presistence.DbContext;
using ClinicManagementSystem.DAL.presistence.models;
using ClinicManagementSystem.DAL.Specification;

namespace ClinicManagementSystem.BLL.Services.Interfaces
{
    public interface IPatientService
    {
        public Task<IEnumerable<GetPatientDetailsDTO>> GetAllAsync();


        public Task<GetPatientDetailsDTO?> GetEntityByIdAsync(int id);

        public  Task AddAsync(CreatePatientDTO entity);

        public Task UpdateAsync(EditPatientDTO entity);
        public Task DeleteAsync(GetPatientDetailsDTO entity);
    }
}
