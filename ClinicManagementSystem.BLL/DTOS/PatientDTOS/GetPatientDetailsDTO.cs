using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using ClinicManagementSystem.DAL.presistence.models;

namespace ClinicManagementSystem.BLL.DTOS.PatientDTOS
{
    public class GetPatientDetailsDTO
    {
        public int Id { get; set; }

        public string FullName { get; set; } = null!;


        public string PhoneNumber { get; set; } = null!;


        public DateOnly DateofBirth { get; set; }

        public Gender Gender { get; set; }

        public string? UserId { get; set; }


    }
}
