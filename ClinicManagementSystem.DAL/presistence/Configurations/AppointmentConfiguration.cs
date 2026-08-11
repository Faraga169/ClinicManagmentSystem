using System;
using System.Collections.Generic;
using System.Text;
using ClinicManagementSystem.DAL.presistence.models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicManagementSystem.DAL.presistence.Configurations
{
    public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
    {
        public void Configure(EntityTypeBuilder<Appointment> builder)
        {
            
            builder.HasOne(a => a.MedicalRecord)        
                   .WithOne(m => m.Appointment)        
                   .HasForeignKey<MedicalRecord>(m => m.AppointmentId) 
                   .OnDelete(DeleteBehavior.Cascade);


            builder.Property(a => a.AppointmentStatus)
                   .HasConversion<string>() 
                   .IsRequired();
        }
    }
}
