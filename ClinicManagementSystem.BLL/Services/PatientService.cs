using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using ClinicManagementSystem.BLL.DTOS;
using ClinicManagementSystem.BLL.DTOS.PatientDTOS;
using ClinicManagementSystem.BLL.Services.Interfaces;
using ClinicManagementSystem.BLL.Specifications;
using ClinicManagementSystem.DAL.presistence.models;
using ClinicManagementSystem.DAL.Repository;
using Microsoft.AspNetCore.Identity;

namespace ClinicManagementSystem.BLL.Services
{
    public class PatientService(IUnitOfWork unitOfWork,IMapper mapper,UserManager<User> userManager,RoleManager<IdentityRole> roleManager) : IPatientService
    {
        public async Task<IEnumerable<GetPatientDetailsDTO>> GetAllAsync()
        {
            var PatientWithAppointmentsSpecification = new PatientWithAppointmentsSpecification();
            var Patients= await unitOfWork.Repository<int,Patient>().GetAllAsync(PatientWithAppointmentsSpecification);
            var PatientsDTO = mapper.Map<IEnumerable<Patient>, IEnumerable<GetPatientDetailsDTO>>(Patients);
            return PatientsDTO;
        }

        public async Task<GetPatientDetailsDTO?> GetEntityByIdAsync(int id)
        {
            var PatientWithAppointmentsSpecification = new PatientWithAppointmentsSpecification(id);
            var Patient = await unitOfWork.Repository<int, Patient>().GetEntityByIdAsync(PatientWithAppointmentsSpecification);
            var PatientDTO = mapper.Map<Patient, GetPatientDetailsDTO>(Patient!);
            return PatientDTO;
        }
        public async Task AddAsync(CreatePatientDTO entity)
        {
            var User = new User()
            {
                FirstName = "No Name",
                LastName = "No Name",
                UserName = entity.FullName,
                Email = entity.FullName.Replace(" ", "") + "@gmail.com",
                PasswordHash = entity.Password,
                PhoneNumber=entity.PhoneNumber,
                RoleName = "Patient"
            };

            var result = await userManager.CreateAsync(User, entity.Password);

            if (!result.Succeeded)
            {
                var error = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"User creation failed: {error}");
            }
            var PatientDTO = mapper.Map<CreatePatientDTO, Patient>(entity);
            PatientDTO.UserId = User.Id;
            if (!await roleManager.RoleExistsAsync("Patient"))
            {
                await roleManager.CreateAsync(new IdentityRole("Patient"));
            }
            await userManager.AddToRoleAsync(User, "Patient");
            await unitOfWork.Repository<int,Patient>().AddAsync(PatientDTO);
           await unitOfWork.CompleteAsync();

        }


        public async Task UpdateAsync(EditPatientDTO entity)
        {
            var user = await userManager.FindByIdAsync(entity.UserId!);
            if (user == null)
                throw new Exception("User not found");


            user.UserName = entity.FullName;
            user.Email = entity.FullName.Replace(" ", "") + "@gmail.com";
            user.PhoneNumber = entity.PhoneNumber;

            var result = await userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                var error = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"User Update failed: {error}");
            }

            var PatientDTO = mapper.Map<EditPatientDTO, Patient>(entity);
            unitOfWork.Repository<int, Patient>().Update(PatientDTO);
           await unitOfWork.CompleteAsync();
        }

        public async Task DeleteAsync(GetPatientDetailsDTO entity)
        {
            var PatientDTO = mapper.Map<GetPatientDetailsDTO, Patient>(entity);
           
            unitOfWork.Repository<int, Patient>().Delete(PatientDTO);
           await unitOfWork.CompleteAsync();
        }

    }
}
