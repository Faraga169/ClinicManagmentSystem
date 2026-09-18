using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using ClinicManagementSystem.BLL.DTOS;
using ClinicManagementSystem.BLL.DTOS.AppointmentDTOS;
using ClinicManagementSystem.BLL.Services.Interfaces;
using ClinicManagementSystem.BLL.Specifications;
using ClinicManagementSystem.DAL.presistence.models;
using ClinicManagementSystem.DAL.Repository;

namespace ClinicManagementSystem.BLL.Services
{
    public class AppointmentService(IUnitOfWork unitOfWork,IMapper mapper):IAppointmentService
    {
        public async Task<IEnumerable<GetAppointmentDetailsDTO>> GetAllAsync()
        {
            var AppointmentsSpecification = new AppointmentSpecification();
            var Appointments = await unitOfWork.Repository<int, Appointment>().GetAllAsync(AppointmentsSpecification);
            var AppointmentsDTO = mapper.Map<IEnumerable<Appointment>, IEnumerable<GetAppointmentDetailsDTO>>(Appointments);
            return AppointmentsDTO;
        }

        public async Task<GetAppointmentDetailsDTO?> GetEntityByIdAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Valid appointment ID is required.", nameof(id));
            }

            var AppointmentsSpecification = new AppointmentSpecification(id);
            var Appointments = await unitOfWork.Repository<int, Appointment>().GetEntityByIdAsync(AppointmentsSpecification);

            if (Appointments == null)
            {
                throw new KeyNotFoundException($"Appointment with ID {id} was not found in the database!");
            }
            var AppointmentsDTO = mapper.Map<Appointment, GetAppointmentDetailsDTO>(Appointments!);

            return AppointmentsDTO;
        }
        public async Task AddAsync(CreateAppointmentDTO entity)
        {
            if (entity == null)
            {
                throw new ArgumentNullException(nameof(entity), "Appointment data cannot be null.");
            }

            if (entity.PatientId <= 0)
            {
                throw new ArgumentException("Valid patient ID is required.", nameof(entity.PatientId));
            }

            if (entity.DoctorId <= 0)
            {
                throw new ArgumentException("Valid doctor ID is required.", nameof(entity.DoctorId));
            }

            if (entity.AppointmentDate <= DateTime.UtcNow.Date)
            {
                throw new ArgumentException("Appointment date must be in the future.", nameof(entity.AppointmentDate));
            }

            var patientSpec = new AppointmentSpecification(entity.AppointmentDate, null, entity.PatientId);
            var patientAppointments = await unitOfWork.Repository<int, Appointment>().GetAllAsync(patientSpec);

            if (patientAppointments != null && patientAppointments.Any())
            {
                throw new InvalidOperationException("Patient cannot be booked with two doctors at the same time.");
            }

            var AppointmentsDTO = mapper.Map<CreateAppointmentDTO, Appointment>(entity);
            await unitOfWork.Repository<int, Appointment>().AddAsync(AppointmentsDTO);
            await unitOfWork.CompleteAsync();
        }


        public async Task UpdateAsync(EditAppointmentDTO entity)
        {
            if (entity == null)
            {
                throw new ArgumentNullException(nameof(entity), "Appointment data cannot be null.");
            }

            if (entity.Id <= 0)
            {
                throw new ArgumentException("Valid appointment ID is required.", nameof(entity.Id));
            }

            if (entity.PatientId <= 0)
            {
                throw new ArgumentException("Valid patient ID is required.", nameof(entity.PatientId));
            }

            if (entity.DoctorId <= 0)
            {
                throw new ArgumentException("Valid doctor ID is required.", nameof(entity.DoctorId));
            }

            // Only validate date if it's being changed to a future date (not for status-only updates)
            if (entity.AppointmentDate < DateTime.Now && entity.AppointmentStatus == Status.Pending)
            {
                throw new ArgumentException("Appointment date cannot be in the past for pending appointments.", nameof(entity.AppointmentDate));
            }

            try
            {
                var AppointmentsSpecification = new AppointmentSpecification(entity.Id);
                var existingAppointment = await unitOfWork.Repository<int, Appointment>().GetEntityByIdAsync(AppointmentsSpecification);

                if (existingAppointment == null)
                {
                    throw new KeyNotFoundException($"Appointment with ID {entity.Id} not found.");
                }

                var AppointmentsDTO = mapper.Map<EditAppointmentDTO, Appointment>(entity);
                unitOfWork.Repository<int, Appointment>().Update(AppointmentsDTO);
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
                throw new InvalidOperationException($"An unexpected error occurred while updating appointment: {ex.Message}", ex);
            }
        }

        public async Task DeleteAsync(GetAppointmentDetailsDTO entity)
        {
            if (entity == null)
            {
                throw new ArgumentNullException(nameof(entity), "Appointment data cannot be null.");
            }

            if (entity.Id <= 0)
            {
                throw new ArgumentException("Valid appointment ID is required.", nameof(entity.Id));
            }

            try
            {
                var AppointmentsSpecification = new AppointmentSpecification(entity.Id);
                var existingAppointment = await unitOfWork.Repository<int, Appointment>().GetEntityByIdAsync(AppointmentsSpecification);

                if (existingAppointment == null)
                {
                    throw new KeyNotFoundException("Appointment not found.");
                }

                if (existingAppointment.AppointmentStatus == Status.Approved)
                {
                    throw new InvalidOperationException("Cannot delete an appointment that has already been accepted. Please cancel it instead.");
                }

                if (existingAppointment.AppointmentStatus == Status.Completed)
                {
                    throw new InvalidOperationException("Cannot delete a completed appointment.");
                }

                // Set status to Cancelled instead of hard delete for audit trail
                existingAppointment.AppointmentStatus = Status.Cancelled;
                unitOfWork.Repository<int, Appointment>().Update(existingAppointment);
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
            catch (InvalidOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"An unexpected error occurred while deleting appointment: {ex.Message}", ex);
            }
        }
    }
}
