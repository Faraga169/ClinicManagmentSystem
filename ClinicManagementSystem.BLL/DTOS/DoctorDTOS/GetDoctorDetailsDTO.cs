using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Http;

namespace ClinicManagementSystem.BLL.DTOS.DoctorDTOS
{
    public class GetDoctorDetailsDTO
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;

        public string Specialty { get; set; } = null!;

        public decimal Price { get; set; }

        public List<int> AvaliableDays { get; set; } = new List<int>();

        public string? ImageUrl { get; set; }

        public IFormFile? Image { get; set; }
        public TimeSpan StartHour { get; set; }

        public TimeSpan EndHour { get; set; }

        public string? UserId { get; set; }
    }
}
