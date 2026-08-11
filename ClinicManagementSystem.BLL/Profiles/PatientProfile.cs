using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using ClinicManagementSystem.BLL.DTOS;
using ClinicManagementSystem.BLL.DTOS.PatientDTOS;
using ClinicManagementSystem.DAL.presistence.models;

namespace ClinicManagementSystem.BLL.Profiles
{
    public class PatientProfile:Profile
    {

        public PatientProfile()
        {
            CreateMap<Patient, GetPatientDetailsDTO>().ReverseMap();
            CreateMap<CreatePatientDTO, Patient>().ReverseMap();
            CreateMap<EditPatientDTO, Patient>().ReverseMap();
        }

    }
}
