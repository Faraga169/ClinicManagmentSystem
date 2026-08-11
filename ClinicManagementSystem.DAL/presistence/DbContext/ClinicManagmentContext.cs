using System;
using System.Collections.Generic;
using System.Text;
using ClinicManagementSystem.DAL.presistence.models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagementSystem.DAL.presistence.DbContext
{
    public class ClinicManagmentContext : IdentityDbContext<User>
    {

        public ClinicManagmentContext(DbContextOptions<ClinicManagmentContext> options):base(options)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfigurationsFromAssembly(typeof(Assembly).Assembly);
        }

        public virtual DbSet<Doctor> Doctors { get; set; }

        public virtual DbSet<Patient> Patients { get; set; }    

        public virtual DbSet<Appointment> Appointments { get; set; }

        public virtual DbSet<MedicalRecord> MedicalRecords { get; set; }

    }
}
