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

            if (entity.AppointmentDate < DateTime.Now)
            {
                throw new ArgumentException("Appointment date cannot be in the past.", nameof(entity.AppointmentDate));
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

            var AppointmentsSpecification = new AppointmentSpecification(entity.Id);
            var existingAppointment = await unitOfWork.Repository<int, Appointment>().GetEntityByIdAsync(AppointmentsSpecification);

            if (existingAppointment == null)
            {
                throw new KeyNotFoundException("Appointment not found.");
            }

            if (existingAppointment.AppointmentStatus == Status.Approved)
            {
                throw new InvalidOperationException("Cannot delete an appointment that has already been accepted.");
            }

            existingAppointment.AppointmentStatus = Status.Cancelled;

            unitOfWork.Repository<int, Appointment>().Update(existingAppointment);
            await unitOfWork.CompleteAsync();
        }
    }
}
