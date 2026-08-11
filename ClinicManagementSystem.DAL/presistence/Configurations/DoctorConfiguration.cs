using System;
using System.Collections.Generic;
using System.Text;
using ClinicManagementSystem.DAL.presistence.models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicManagementSystem.DAL.presistence.Configurations
{
    public class DoctorConfiguration : IEntityTypeConfiguration<Doctor>
    {
        public void Configure(EntityTypeBuilder<Doctor> builder)
        {
            builder.HasMany(d => d.Appointments).WithOne(A => A.Doctor).HasForeignKey( A=> A.DoctorId).IsRequired().OnDelete(DeleteBehavior.Restrict);

            builder.Property(d=>d.AvaliableDays)
                 .HasConversion<string>()
                 .IsRequired();
        }
    }
}
