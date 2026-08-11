using System;
using System.Collections.Generic;
using System.Text;
using ClinicManagementSystem.BLL.DTOS;
using ClinicManagementSystem.BLL.DTOS.AppointmentDTOS;

namespace ClinicManagementSystem.BLL.Services.Interfaces
{
    public interface IAppointmentService
    {
        public Task<IEnumerable<GetAppointmentDetailsDTO>> GetAllAsync();


        public Task<GetAppointmentDetailsDTO?> GetEntityByIdAsync(int id);

        public Task AddAsync(CreateAppointmentDTO entity);

        public Task UpdateAsync(EditAppointmentDTO entity);
        public Task DeleteAsync(GetAppointmentDetailsDTO entity);
    }
}
