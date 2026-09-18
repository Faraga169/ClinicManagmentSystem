using System;
using System.Collections.Generic;
using System.Text;
using ClinicManagementSystem.BLL.DTOS;
using ClinicManagementSystem.BLL.DTOS.MedicalRecordDTOS;

namespace ClinicManagementSystem.BLL.Services.Interfaces
{
    public interface IMedicalRecordService
    {
        public Task<IEnumerable<GetMedicalRecordDetailsDTO>> GetAllAsync();

        public Task<GetMedicalRecordDetailsDTO?> GetEntityByIdAsync(int id);

        public Task AddAsync(CreateMedicalRecordDTO entity);

        public Task UpdateAsync(EditMedicalRecordDTO entity);

        public Task DeleteAsync(GetMedicalRecordDetailsDTO entity);
    }
}
