using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using ClinicManagementSystem.BLL.Common.Services.AttachmentService;
using ClinicManagementSystem.BLL.DTOS;
using ClinicManagementSystem.BLL.DTOS.DoctorDTOS;
using ClinicManagementSystem.BLL.Services.Interfaces;
using ClinicManagementSystem.BLL.Specifications;
using ClinicManagementSystem.DAL.Migrations;
using ClinicManagementSystem.DAL.presistence.models;
using ClinicManagementSystem.DAL.Repository;
using Microsoft.AspNetCore.Identity;

namespace ClinicManagementSystem.BLL.Services
{
    public class DoctorService(IUnitOfWork unitOfWork,IMapper mapper,UserManager<User> userManager,RoleManager<IdentityRole> roleManager,IAttachmentService attachmentService):IDoctorService
    {
        public async Task<IEnumerable<GetDoctorDetailsDTO>> GetAllAsync()
        {
           
            var doctorWithAppointmentsSpecification = new DoctorWithAppointmentsSpecification();
            var doctors = await unitOfWork.Repository<int, Doctor>().GetAllAsync(doctorWithAppointmentsSpecification);

          
            var doctorsDTO = mapper.Map<IEnumerable<Doctor>, IEnumerable<GetDoctorDetailsDTO>>(doctors);
            if (doctorsDTO != null)
            {
                foreach (var doctorDto in doctorsDTO)
                {
                    var doctorEntity = doctors.FirstOrDefault(d=>d.Id==doctorDto.Id);
                    if (doctorEntity != null)
                        foreach (var daynames in doctorEntity.AvaliableDays.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList()) { 
                        
                          var dayno = (int)Enum.Parse(typeof(AvaliableDays), daynames);
                            doctorDto.AvaliableDays.Add(dayno);
                        }
                 

                }
                return doctorsDTO;
            }

            return null!;
        }

        public async Task<GetDoctorDetailsDTO?> GetEntityByIdAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Valid doctor ID is required.", nameof(id));
            }

            var DoctorWithAppointmentsSpecification = new DoctorWithAppointmentsSpecification(id);
            var Doctor = await unitOfWork.Repository<int, Doctor>().GetEntityByIdAsync(DoctorWithAppointmentsSpecification);

            if (Doctor == null)
            {
                throw new KeyNotFoundException($"Doctor with ID {id} was not found in the database!");
            }

            var DoctorDTO = mapper.Map<Doctor, GetDoctorDetailsDTO>(Doctor);

            if (Doctor.AvaliableDays != null && !string.IsNullOrEmpty(Doctor.AvaliableDays))
            {
                var dayNames = Doctor.AvaliableDays.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();
                foreach (var day in dayNames)
                {
                    if (Enum.TryParse<AvaliableDays>(day, out var dayEnum))
                    {
                        DoctorDTO.AvaliableDays.Add((int)dayEnum);
                    }
                }
            }

            return DoctorDTO;
        }

    
        public async Task AddAsync(CreateDoctorDTO entity)
        {
            if (entity == null)
            {
                throw new ArgumentNullException(nameof(entity), "Doctor data cannot be null.");
            }

            if (string.IsNullOrWhiteSpace(entity.FullName))
            {
                throw new ArgumentException("Doctor full name is required.", nameof(entity.FullName));
            }

            if (string.IsNullOrWhiteSpace(entity.Password))
            {
                throw new ArgumentException("Password is required.", nameof(entity.Password));
            }

            try
            {
                // Create user account
                var User = new User()
                {
                    FirstName = "No Name",
                    LastName = "No Name",
                    UserName = entity.FullName.Replace(" ", ""),
                    Email = entity.FullName.Replace(" ", "") + "@gmail.com",
                    RoleName = "Doctor"
                };

                var result = await userManager.CreateAsync(User, entity.Password);

                if (!result.Succeeded)
                {
                    var error = string.Join(", ", result.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"User creation failed: {error}");
                }

                // Ensure Doctor role exists
                if (!await roleManager.RoleExistsAsync("Doctor"))
                {
                    var roleResult = await roleManager.CreateAsync(new IdentityRole("Doctor"));
                    if (!roleResult.Succeeded)
                    {
                        var roleError = string.Join(", ", roleResult.Errors.Select(e => e.Description));
                        throw new InvalidOperationException($"Role creation failed: {roleError}");
                    }
                }

                // Add user to Doctor role
                var roleAssignResult = await userManager.AddToRoleAsync(User, "Doctor");
                if (!roleAssignResult.Succeeded)
                {
                    var roleError = string.Join(", ", roleAssignResult.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Failed to assign Doctor role: {roleError}");
                }

                // Map DTO to entity
                var Doctor = mapper.Map<CreateDoctorDTO, Doctor>(entity);
                Doctor.UserId = User.Id;

                // Handle image upload - set default if null
                if (entity.Image != null && entity.Image.Length > 0)
                {
                    try
                    {
                        Doctor.ImageUrl = attachmentService.Upload(entity.Image, "Images");
                    }
                    catch (Exception ex)
                    {
                        throw new InvalidOperationException($"Image upload failed: {ex.Message}", ex);
                    }
                }
                else
                {
                    Doctor.ImageUrl = "default-doctor.png"; // Fallback image
                }

                // Handle available days
                if (entity.AvaliableDays != null && entity.AvaliableDays.Count > 0)
                {
                    try
                    {
                        var dayNames = entity.AvaliableDays.Select(dayStr =>
                        {
                            if (int.TryParse(dayStr, out var day))
                            {
                                return ((AvaliableDays)day).ToString();
                            }
                            return dayStr;
                        });

                        Doctor.AvaliableDays = string.Join(",", dayNames);
                    }
                    catch (Exception ex)
                    {
                        throw new InvalidOperationException($"Failed to process available days: {ex.Message}", ex);
                    }
                }

                // Save to database
                await unitOfWork.Repository<int, Doctor>().AddAsync(Doctor);
                await unitOfWork.CompleteAsync();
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
                throw new InvalidOperationException($"An unexpected error occurred while creating doctor: {ex.Message}", ex);
            }
        }


        public async Task UpdateAsync(EditDoctorDTO entity)
        {
            if (entity == null)
            {
                throw new ArgumentNullException(nameof(entity), "Doctor data cannot be null.");
            }

            if (entity.Id <= 0)
            {
                throw new ArgumentException("Valid doctor ID is required.", nameof(entity.Id));
            }

            if (string.IsNullOrWhiteSpace(entity.UserId))
            {
                throw new ArgumentException("User ID is required.", nameof(entity.UserId));
            }

            if (string.IsNullOrWhiteSpace(entity.FullName))
            {
                throw new ArgumentException("Doctor full name is required.", nameof(entity.FullName));
            }

            try
            {
                // 1. Find and update user account
                var user = await userManager.FindByIdAsync(entity.UserId);
                if (user == null)
                    throw new KeyNotFoundException("Associated user not found.");

                user.UserName = entity.FullName.Replace(" ", "");
                user.Email = entity.FullName.Replace(" ", "") + "@gmail.com";

                var result = await userManager.UpdateAsync(user);
                if (!result.Succeeded)
                {
                    var error = string.Join(", ", result.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"User update failed: {error}");
                }

                // 2. Map DTO to entity
                var DoctorDTO = mapper.Map<EditDoctorDTO, Doctor>(entity);

                // 3. Handle image upload with null check
                if (entity.Image != null && entity.Image.Length > 0)
                {
                    try
                    {
                        DoctorDTO.ImageUrl = attachmentService.Upload(entity.Image, "Images");
                    }
                    catch (Exception ex)
                    {
                        throw new InvalidOperationException($"Image upload failed: {ex.Message}", ex);
                    }
                }
                // Note: If no new image provided, ImageUrl from mapping will be used (existing image)

                // 4. Handle available days with safe parsing
                if (entity.AvaliableDays != null && entity.AvaliableDays.Count > 0)
                {
                    try
                    {
                        var dayNames = entity.AvaliableDays.Select(dayStr =>
                        {
                            if (int.TryParse(dayStr, out var day))
                            {
                                return ((AvaliableDays)day).ToString();
                            }
                            return dayStr;
                        });

                        DoctorDTO.AvaliableDays = string.Join(",", dayNames);
                    }
                    catch (Exception ex)
                    {
                        throw new InvalidOperationException($"Failed to process available days: {ex.Message}", ex);
                    }
                }

                // 5. Update doctor record in database
                unitOfWork.Repository<int, Doctor>().Update(DoctorDTO);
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
                throw new InvalidOperationException($"An unexpected error occurred while updating doctor: {ex.Message}", ex);
            }
        }

        public async Task DeleteAsync(GetDoctorDetailsDTO entity)
        {
            if (entity == null)
            {
                throw new ArgumentNullException(nameof(entity), "Doctor data cannot be null.");
            }

            if (entity.Id <= 0)
            {
                throw new ArgumentException("Valid doctor ID is required.", nameof(entity.Id));
            }

            if (string.IsNullOrEmpty(entity.UserId))
            {
                throw new ArgumentException("Doctor user ID is required for deletion.", nameof(entity.UserId));
            }

            try
            {
                var DoctorDTO = mapper.Map<GetDoctorDetailsDTO, Doctor>(entity);

                // Delete image file BEFORE deleting doctor record
                if (!string.IsNullOrEmpty(entity.ImageUrl) && entity.ImageUrl != "default-doctor.png")
                {
                    var filepath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\files\\Images", entity.ImageUrl);
                    try
                    {
                        if (File.Exists(filepath))
                        {
                            attachmentService.Delete(filepath);
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log the error but don't fail the doctor deletion
                        Console.WriteLine($"Warning: Failed to delete image file: {ex.Message}");
                    }
                }

                // Delete doctor record from database
                unitOfWork.Repository<int, Doctor>().Delete(DoctorDTO);
                await unitOfWork.CompleteAsync();

                // Delete associated Identity user account AFTER successful database commit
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
                throw new InvalidOperationException($"An unexpected error occurred while deleting doctor: {ex.Message}", ex);
            }
        }
    }
}
