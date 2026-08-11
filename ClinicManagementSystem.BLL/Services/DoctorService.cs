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
            var DoctorWithAppointmentsSpecification = new DoctorWithAppointmentsSpecification(id);
            var Doctor = await unitOfWork.Repository<int, Doctor>().GetEntityByIdAsync(DoctorWithAppointmentsSpecification);
            var DoctorDTO = mapper.Map<Doctor, GetDoctorDetailsDTO>(Doctor!);
            if (DoctorDTO != null) {

                if (Doctor is not null) {

                    var dayNames = Doctor.AvaliableDays.Split(',').ToList();
                    foreach(var day in dayNames) {

                        var dayenum=(int)Enum.Parse(typeof(AvaliableDays),day);
                        DoctorDTO.AvaliableDays.Add(dayenum);
                    }
                   
                    return DoctorDTO;
                }

                return null!;
            }
            return DoctorDTO;
        }

    
        public async Task AddAsync(CreateDoctorDTO entity)
        {
            var User = new User()
            {
                FirstName="No Name",
                LastName= "No Name",
                UserName =entity.FullName,
                Email=entity.FullName.Replace(" ","")+"@gmail.com",
                PasswordHash=entity.Password,
                RoleName="Doctor"
            };
           
            var result = await userManager.CreateAsync(User, entity.Password);

            if (!result.Succeeded)
            {
                var error = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"User creation failed: {error}");
            }

            var Doctor = mapper.Map<CreateDoctorDTO, Doctor>(entity);
            Doctor.ImageUrl = attachmentService.Upload(entity.Image, "Images");

            if (entity.AvaliableDays != null)
            {
                var dayNames = entity.AvaliableDays.Select(dayStr =>
                {
                    var day=int.Parse(dayStr);

                     return ((AvaliableDays)day).ToString();
                });

               Doctor.AvaliableDays = string.Join(",", dayNames);
              
            }
            Doctor.UserId = User.Id;
            if (!await roleManager.RoleExistsAsync("Doctor"))
            {
                await roleManager.CreateAsync(new IdentityRole("Doctor"));
            }
            await userManager.AddToRoleAsync(User, "Doctor");
            await unitOfWork.Repository<int, Doctor>().AddAsync(Doctor);
            await unitOfWork.CompleteAsync();

        }


        public async Task UpdateAsync(EditDoctorDTO entity)
        {
           
            var user = await userManager.FindByIdAsync(entity.UserId!);
            if (user == null) 
                throw new Exception("User not found");

            
            user.UserName = entity.FullName;
            user.Email = entity.FullName.Replace(" ", "") + "@gmail.com";

            var result = await userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                var error = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"User Update failed: {error}");
            }

            var DoctorDTO = mapper.Map<EditDoctorDTO, Doctor>(entity);
            DoctorDTO.ImageUrl = attachmentService.Upload(entity.Image, "Images");
            if (entity.AvaliableDays != null)
            {

                var dayNames = entity.AvaliableDays.Select(dayStr =>
                {
                    var day = int.Parse(dayStr);

                    return ((AvaliableDays)day).ToString();
                });
                DoctorDTO.AvaliableDays = string.Join(",", dayNames);

            }
            unitOfWork.Repository<int, Doctor>().Update(DoctorDTO);
            await unitOfWork.CompleteAsync();
        }

        public async Task DeleteAsync(GetDoctorDetailsDTO entity)
        {
            var DoctorDTO = mapper.Map<GetDoctorDetailsDTO, Doctor>(entity);
            
            
            unitOfWork.Repository<int, Doctor>().Delete(DoctorDTO);
            var filepath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\files\\Images", entity.ImageUrl); 
            attachmentService.Delete(filepath);
            if (!string.IsNullOrEmpty(DoctorDTO.UserId))
            {
                var user = await userManager.FindByIdAsync(DoctorDTO.UserId);
                if (user != null)
                {
                    var result = await userManager.DeleteAsync(user);
                    if (!result.Succeeded)
                    {
                       
                        throw new Exception("Failed to delete the associated identity user account.");
                    }
                }
            }
            await unitOfWork.CompleteAsync();
        }
    }
}
