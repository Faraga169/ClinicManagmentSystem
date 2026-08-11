using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using ClinicManagementSystem.BLL.DTOS;
using ClinicManagementSystem.BLL.DTOS.AppointmentDTOS;
using ClinicManagementSystem.DAL.presistence.models;

namespace ClinicManagementSystem.BLL.Profiles
{
    public class AppointmentProfile:Profile
    {
        public AppointmentProfile()
        {

            CreateMap<Appointment, GetAppointmentDetailsDTO>().ForMember(dest => dest.FullName, src => src.MapFrom(a => a.Doctor.FullName))
                                                  .ForMember(dest => dest.DoctorName, src => src.MapFrom(a => a.Patient.FullName))
                                                 .ForMember(dest => dest.DoctorSpecialty, src => src.MapFrom(a => a.Doctor.Specialty))
                                                 .ReverseMap();

            CreateMap<EditAppointmentDTO, Appointment>().ReverseMap();

            CreateMap<CreateAppointmentDTO, Appointment>().ReverseMap();


        }
    }
}
