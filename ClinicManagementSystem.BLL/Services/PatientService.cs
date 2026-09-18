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
            if (id <= 0)
            {
                throw new ArgumentException("Valid patient ID is required.", nameof(id));
            }

            var PatientWithAppointmentsSpecification = new PatientWithAppointmentsSpecification(id);
            var Patient = await unitOfWork.Repository<int, Patient>().GetEntityByIdAsync(PatientWithAppointmentsSpecification);

            if (Patient == null)
            {
                throw new KeyNotFoundException($"Patient with ID {id} was not found in the database!");
            }

            var PatientDTO = mapper.Map<Patient, GetPatientDetailsDTO>(Patient);
            return PatientDTO;
        }
        public async Task AddAsync(CreatePatientDTO entity)
        {
            if (entity == null)
            {
                throw new ArgumentNullException(nameof(entity), "Patient data cannot be null.");
            }

            if (string.IsNullOrWhiteSpace(entity.FullName))
            {
                throw new ArgumentException("Patient full name is required.", nameof(entity.FullName));
            }

            if (string.IsNullOrWhiteSpace(entity.PhoneNumber))
            {
                throw new ArgumentException("Phone number is required.", nameof(entity.PhoneNumber));
            }

            // If UserId is provided (from Guest Sign-up), use it
            // If UserId is null (from Admin create), create a new user
            string userId = entity.UserId;

            if (string.IsNullOrEmpty(userId))
            {
                // Admin is creating patient - need to create user account too
                var User = new User()
                {
                    FirstName = entity.FullName,
                    LastName = entity.FullName,
                    UserName = entity.FullName.Replace(" ", ""),
                    Email = entity.FullName.Replace(" ", "") + "@gmail.com",
                    PhoneNumber = entity.PhoneNumber,
                    RoleName = "Patient"
                };

                var result = await userManager.CreateAsync(User, entity.Password ?? "Patient@123");

                if (!result.Succeeded)
                {
                    var error = string.Join(", ", result.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"User creation failed: {error}");
                }

                if (!await roleManager.RoleExistsAsync("Patient"))
                {
                    await roleManager.CreateAsync(new IdentityRole("Patient"));
                }

                await userManager.AddToRoleAsync(User, "Patient");
                userId = User.Id;
            }

            // Create patient record with the user ID
            var PatientDTO = mapper.Map<CreatePatientDTO, Patient>(entity);
            PatientDTO.UserId = userId;

            await unitOfWork.Repository<int, Patient>().AddAsync(PatientDTO);
            await unitOfWork.CompleteAsync();
        }


        public async Task UpdateAsync(EditPatientDTO entity)
        {
            if (entity == null)
            {
                throw new ArgumentNullException(nameof(entity), "Patient data cannot be null.");
            }

            if (string.IsNullOrWhiteSpace(entity.UserId))
            {
                throw new ArgumentException("User ID is required.", nameof(entity.UserId));
            }

            if (string.IsNullOrWhiteSpace(entity.FullName))
            {
                throw new ArgumentException("Patient full name is required.", nameof(entity.FullName));
            }

            if (string.IsNullOrWhiteSpace(entity.PhoneNumber))
            {
                throw new ArgumentException("Phone number is required.", nameof(entity.PhoneNumber));
            }

            try
            {
                var user = await userManager.FindByIdAsync(entity.UserId);
                if (user == null)
                    throw new KeyNotFoundException("Associated user not found.");

                user.UserName = entity.FullName;
                user.Email = entity.FullName.Replace(" ", "") + "@gmail.com";
                user.PhoneNumber = entity.PhoneNumber;

                var result = await userManager.UpdateAsync(user);
                if (!result.Succeeded)
                {
                    var error = string.Join(", ", result.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"User Update failed: {error}");
                }

                // If new password is provided, update it
                if (!string.IsNullOrWhiteSpace(entity.NewPassword))
                {
                    var token = await userManager.GeneratePasswordResetTokenAsync(user);
                    var passwordResult = await userManager.ResetPasswordAsync(user, token, entity.NewPassword);
                    if (!passwordResult.Succeeded)
                    {
                        var error = string.Join(", ", passwordResult.Errors.Select(e => e.Description));
                        throw new InvalidOperationException($"Password update failed: {error}");
                    }
                }

                var PatientDTO = mapper.Map<EditPatientDTO, Patient>(entity);
                unitOfWork.Repository<int, Patient>().Update(PatientDTO);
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
                throw new InvalidOperationException($"An unexpected error occurred while updating patient: {ex.Message}", ex);
            }
        }

        public async Task DeleteAsync(GetPatientDetailsDTO entity)
        {
            if (entity == null)
            {
                throw new ArgumentNullException(nameof(entity), "Patient data cannot be null.");
            }

            if (entity.Id <= 0)
            {
                throw new ArgumentException("Valid patient ID is required.", nameof(entity.Id));
            }

            if (string.IsNullOrEmpty(entity.UserId))
            {
                throw new ArgumentException("Patient user ID is required for deletion.", nameof(entity.UserId));
            }

            try
            {
                // Delete patient record first
                var PatientDTO = mapper.Map<GetPatientDetailsDTO, Patient>(entity);
                unitOfWork.Repository<int, Patient>().Delete(PatientDTO);
                await unitOfWork.CompleteAsync();

                // Delete associated Identity user account
                if (!string.IsNullOrEmpty(entity.UserId))
                {
                    var user = await userManager.FindByIdAsync(entity.UserId);
                    if (user != null)
                    {
                        var result = await userManager.DeleteAsync(user);
                        if (!result.Succeeded)
                        {
                            var error = string.Join(", ", result.Errors.Select(e => e.Description));
                            throw new InvalidOperationException($"Failed to delete the associated identity user account: {error}");
                        }
                    }
                }
            }
            catch (ArgumentException)
            {
                throw;
            }
            catch (InvalidOperationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"An unexpected error occurred while deleting patient: {ex.Message}", ex);
            }
        }

    }
}
