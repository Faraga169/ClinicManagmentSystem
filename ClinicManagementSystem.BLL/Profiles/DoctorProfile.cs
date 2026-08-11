using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using ClinicManagementSystem.BLL.DTOS;
using ClinicManagementSystem.BLL.DTOS.DoctorDTOS;
using ClinicManagementSystem.DAL.presistence.models;

namespace ClinicManagementSystem.BLL.Profiles
{
    public class DoctorProfile:Profile
    {

        public DoctorProfile()
        {

            CreateMap<Doctor, GetDoctorDetailsDTO>().ForMember(dest => dest.AvaliableDays, opt => opt.Ignore()).ReverseMap().ForMember(dest => dest.AvaliableDays, opt => opt.Ignore());
            CreateMap<CreateDoctorDTO, Doctor>().ForMember(dest => dest.AvaliableDays, opt => opt.Ignore()).ForMember(dest => dest.ImageUrl,opt=>opt.Ignore()).ReverseMap().ForMember(dest => dest.AvaliableDays, opt => opt.Ignore());
            CreateMap<EditDoctorDTO, Doctor>().ForMember(dest => dest.AvaliableDays, opt => opt.Ignore()).ReverseMap().ForMember(dest => dest.AvaliableDays, opt => opt.Ignore());
        }
    }
}
