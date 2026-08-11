using System;
using System.Collections.Generic;
using System.Text;
using ClinicManagementSystem.DAL.presistence.models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicManagementSystem.DAL.presistence.Configurations
{
    public class PatientConfiguration : IEntityTypeConfiguration<Patient>
    {
        public void Configure(EntityTypeBuilder<Patient> builder)
        {
          builder.HasMany(p=>p.Appointments).WithOne(p => p.Patient).HasForeignKey(p => p.PatientId).IsRequired().OnDelete(DeleteBehavior.Restrict);


            builder.Property(p=>p.Gender)
                 .HasConversion<string>()
                 .IsRequired();
        }
    }
}
