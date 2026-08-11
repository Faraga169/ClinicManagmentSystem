using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using ClinicManagementSystem.BLL.DTOS;
using ClinicManagementSystem.BLL.DTOS.MedicalRecordDTOS;
using ClinicManagementSystem.DAL.presistence.models;

namespace ClinicManagementSystem.BLL.Profiles
{
    public class MedicalRecordProfile:Profile
    {
        public MedicalRecordProfile()
        {

            CreateMap<MedicalRecord, GetMedicalRecordDetailsDTO>().ForMember(dest => dest.DoctorName, src => src.MapFrom(a => a.Appointment.Doctor.FullName))
                                                 .ForMember(dest => dest.PatientName, src => src.MapFrom(a => a.Appointment.Patient.FullName))
                                                 .ReverseMap();

            CreateMap<CreateMedicalRecordDTO, MedicalRecord>().ReverseMap();

        }
       
    }
}
