using AutoMapper;
using ClinicManagementSystem.BLL.Common.Services.AttachmentService;
using ClinicManagementSystem.BLL.Profiles;
using ClinicManagementSystem.BLL.Services;
using ClinicManagementSystem.BLL.Services.Interfaces;
using ClinicManagementSystem.DAL.presistence.DbContext;
using ClinicManagementSystem.DAL.presistence.models;
using ClinicManagementSystem.DAL.Repository;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagementSystem.PL
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            builder.Services.AddDbContext<ClinicManagmentContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

         
          

            builder.Services.AddTransient<IAttachmentService, AttachmentService>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

            builder.Services.AddScoped<IDoctorService, DoctorService>();

            builder.Services.AddScoped<IPatientService, PatientService>();

            builder.Services.AddScoped<IAppointmentService, AppointmentService>();

            builder.Services.AddScoped<IMedicalRecordService, MedicalRecordService>();

            //builder.Services.AddScoped<IMapper, Mapper>();

            builder.Services.AddScoped(typeof(IGenericRepository<,>), typeof(GenericRepository<,>));

            builder.Services.AddAutoMapper(s => s.AddProfiles(new List<Profile>() { new DoctorProfile(), new MedicalRecordProfile(), new PatientProfile(), new AppointmentProfile() }));

            builder.Services.AddIdentity<User, IdentityRole>().AddEntityFrameworkStores<ClinicManagmentContext>();

            builder.Services.ConfigureApplicationCookie(options =>
            {

                options.LoginPath = "/Guest/Guest/Login";
                options.AccessDeniedPath = "/Guest/Guest/AccessDenied";


            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();
         
            app.MapAreaControllerRoute(
                name: "AdminArea",
                areaName: "Admin",
                pattern: "Admin/{controller=Doctor}/{action=Index}/{id?}").WithStaticAssets(); 

          


            app.MapAreaControllerRoute(
                name: "PatientArea",
                areaName: "Patient",
                pattern: "Patient/{controller=Appointment}/{action=MyAppointments}/{id?}").WithStaticAssets();

            app.MapAreaControllerRoute(
               name: "DoctorArea",
               areaName: "Doctor",
               pattern: "Doctor/{controller=DoctorRole}/{action=Dashboard}/{id?}").WithStaticAssets();

            app.MapAreaControllerRoute(
             name: "GuestArea",
             areaName: "Guest",
             pattern: "{area=Guest}/{controller=Guest}/{action=Login}/{id?}").WithStaticAssets();


         

            app.Run();
        }
    }
}
