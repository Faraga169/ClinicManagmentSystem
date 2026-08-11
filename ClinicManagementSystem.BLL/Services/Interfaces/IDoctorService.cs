using System;
using System.Collections.Generic;
using System.Text;
using ClinicManagementSystem.BLL.DTOS;
using ClinicManagementSystem.BLL.DTOS.DoctorDTOS;

namespace ClinicManagementSystem.BLL.Services.Interfaces
{
    public interface IDoctorService
    {
        public Task<IEnumerable<GetDoctorDetailsDTO>> GetAllAsync();


        public Task<GetDoctorDetailsDTO?> GetEntityByIdAsync(int id);

       

        public Task AddAsync(CreateDoctorDTO entity);

        public Task UpdateAsync(EditDoctorDTO entity);
        public Task DeleteAsync(GetDoctorDetailsDTO entity);
    }
}
