using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using ClinicManagementSystem.BLL.DTOS;
using ClinicManagementSystem.BLL.DTOS.MedicalRecordDTOS;
using ClinicManagementSystem.BLL.Services.Interfaces;
using ClinicManagementSystem.BLL.Specifications;
using ClinicManagementSystem.DAL.presistence.models;
using ClinicManagementSystem.DAL.Repository;

namespace ClinicManagementSystem.BLL.Services
{
    public class MedicalRecordService(IUnitOfWork unitOfWork,IMapper mapper):IMedicalRecordService
    {
        public async Task<IEnumerable<GetMedicalRecordDetailsDTO>> GetAllAsync()
        {
            var MedicalSpecification = new MedicalSpecification();
            var MedicalRecords = await unitOfWork.Repository<int, MedicalRecord>().GetAllAsync(MedicalSpecification);
            var MedicalRecordsDTO = mapper.Map<IEnumerable<MedicalRecord>, IEnumerable<GetMedicalRecordDetailsDTO>>(MedicalRecords);
            return MedicalRecordsDTO;
        }

        public async Task<GetMedicalRecordDetailsDTO?> GetEntityByIdAsync(int id)
        {
            var MedicalSpecification = new MedicalSpecification(id);
            var MedicalRecord = await unitOfWork.Repository<int, MedicalRecord>().GetEntityByIdAsync(MedicalSpecification);
            var MedicalRecordDTO = mapper.Map<MedicalRecord, GetMedicalRecordDetailsDTO>(MedicalRecord!);
            return MedicalRecordDTO;
        }
        public async Task AddAsync(CreateMedicalRecordDTO entity)
        {
            var MedicalRecordsDTO = mapper.Map<CreateMedicalRecordDTO, MedicalRecord>(entity);

            await unitOfWork.Repository<int, MedicalRecord>().AddAsync(MedicalRecordsDTO);
            await unitOfWork.CompleteAsync();

        }


    }
}
