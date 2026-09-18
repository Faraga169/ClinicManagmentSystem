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
    public class MedicalRecordService(IUnitOfWork unitOfWork, IMapper mapper) : IMedicalRecordService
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

            if (MedicalRecord == null)
            {
                throw new KeyNotFoundException($"Medical record with ID {id} was not found in the database!");
            }

            var MedicalRecordDTO = mapper.Map<MedicalRecord, GetMedicalRecordDetailsDTO>(MedicalRecord);
            return MedicalRecordDTO;
        }

        public async Task AddAsync(CreateMedicalRecordDTO entity)
        {
            if (entity == null)
            {
                throw new ArgumentNullException(nameof(entity), "Medical record data cannot be null.");
            }

            if (entity.AppointmentId <= 0)
            {
                throw new ArgumentException("Valid appointment ID is required.", nameof(entity.AppointmentId));
            }

            if (string.IsNullOrWhiteSpace(entity.Diagnosis))
            {
                throw new ArgumentException("Diagnosis is required.", nameof(entity.Diagnosis));
            }

            if (string.IsNullOrWhiteSpace(entity.Prescription))
            {
                throw new ArgumentException("Prescription is required.", nameof(entity.Prescription));
            }

            var MedicalRecordsDTO = mapper.Map<CreateMedicalRecordDTO, MedicalRecord>(entity);
            await unitOfWork.Repository<int, MedicalRecord>().AddAsync(MedicalRecordsDTO);
            await unitOfWork.CompleteAsync();
        }

        public async Task UpdateAsync(EditMedicalRecordDTO entity)
        {
            if (entity == null)
            {
                throw new ArgumentNullException(nameof(entity), "Medical record data cannot be null.");
            }

            if (entity.Id <= 0)
            {
                throw new ArgumentException("Valid record ID is required.", nameof(entity.Id));
            }

            if (string.IsNullOrWhiteSpace(entity.Diagnosis))
            {
                throw new ArgumentException("Diagnosis is required.", nameof(entity.Diagnosis));
            }

            if (string.IsNullOrWhiteSpace(entity.Prescription))
            {
                throw new ArgumentException("Prescription is required.", nameof(entity.Prescription));
            }

            try
            {
                var MedicalSpecification = new MedicalSpecification(entity.Id);
                var existingRecord = await unitOfWork.Repository<int, MedicalRecord>().GetEntityByIdAsync(MedicalSpecification);

                if (existingRecord == null)
                {
                    throw new KeyNotFoundException($"Medical record with ID {entity.Id} not found.");
                }

                var MedicalRecordDTO = mapper.Map<EditMedicalRecordDTO, MedicalRecord>(entity);
                unitOfWork.Repository<int, MedicalRecord>().Update(MedicalRecordDTO);
                await unitOfWork.CompleteAsync();
            }
            catch (ArgumentException)
            {
                throw;
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"An unexpected error occurred while updating medical record: {ex.Message}", ex);
            }
        }

        public async Task DeleteAsync(GetMedicalRecordDetailsDTO entity)
        {
            if (entity == null)
            {
                throw new ArgumentNullException(nameof(entity), "Medical record data cannot be null.");
            }

            if (entity.ID <= 0)
            {
                throw new ArgumentException("Valid record ID is required.", nameof(entity.ID));
            }

            try
            {
                var MedicalSpecification = new MedicalSpecification(entity.ID);
                var existingRecord = await unitOfWork.Repository<int, MedicalRecord>().GetEntityByIdAsync(MedicalSpecification);

                if (existingRecord == null)
                {
                    throw new KeyNotFoundException($"Medical record with ID {entity.ID} not found.");
                }

                unitOfWork.Repository<int, MedicalRecord>().Delete(existingRecord);
                await unitOfWork.CompleteAsync();
            }
            catch (ArgumentException)
            {
                throw;
            }
            catch (KeyNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"An unexpected error occurred while deleting medical record: {ex.Message}", ex);
            }
        }
    }
}
