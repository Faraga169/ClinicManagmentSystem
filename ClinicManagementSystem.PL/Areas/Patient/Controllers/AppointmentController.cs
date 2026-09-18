using System.Numerics;
using ClinicManagementSystem.BLL.DTOS;
using ClinicManagementSystem.BLL.DTOS.AppointmentDTOS;
using ClinicManagementSystem.BLL.DTOS.DoctorDTOS;
using ClinicManagementSystem.BLL.Services.Interfaces;
using ClinicManagementSystem.DAL.presistence.models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ClinicManagementSystem.PL.Areas.Patient.Controllers
{
    [Area("Patient")]
    [Authorize(Roles = "Patient")]
    public class AppointmentController(IAppointmentService appointmentService, IDoctorService doctorService, UserManager<ClinicManagementSystem.DAL.presistence.models.User> userManager, IPatientService patientService, ILogger<AppointmentController> _logger,IMedicalRecordService medicalRecordService) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> MyAppointments()
        {
            try
            {
                var userId = userManager.GetUserId(User);
                var patient = (await patientService.GetAllAsync()).FirstOrDefault(p => p.UserId == userId);

                if (patient == null)
                    return NotFound("Patient profile not found.");

                var appointments = (await appointmentService.GetAllAsync())
                                   .Where(a => a.PatientId == patient.Id);

                return View(appointments);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading appointments for user {UserId}", userManager.GetUserId(User));
                TempData["ErrorMessage"] = "Unable to load your appointments.";
                return View(new List<GetAppointmentDetailsDTO>());
            }
        }

        [HttpPost] 
        public async Task<IActionResult> Filter(string? specialty)
        {
            try
            {
                var doctors = await doctorService.GetAllAsync();

                
                if (!string.IsNullOrWhiteSpace(specialty))
                {
                    doctors = doctors.Where(d => d.Specialty.Contains(specialty, StringComparison.OrdinalIgnoreCase));
                }

              ViewBag.Speciality=specialty;
                return View("Create", doctors);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error filtering doctors");
                TempData["ErrorMessage"] = "Failed to apply filters.";
                return RedirectToAction(nameof(Create));
            }
        }



        [HttpGet]
        public async Task<IActionResult> MedicalDetails(int id)
        {
            try
            {

                var userId = userManager.GetUserId(User);
                var patient = (await patientService.GetAllAsync()).FirstOrDefault(p => p.UserId == userId);

                if (patient == null)
                {
                    TempData["ErrorMessage"] = "Patient profile not found.";
                    return RedirectToAction("MyAppointments");
                }


                var record = (await medicalRecordService.GetAllAsync())
                             .FirstOrDefault(m => m.AppointmentId == id);





                return RedirectToAction("ViewRecord", new {id = record.AppointmentId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching medical record for appointment ID: {Id}", id);
                TempData["ErrorMessage"] = "An error occurred while loading your record.";
                return RedirectToAction("MyAppointments");
            }
        }


        [HttpGet]
        public async Task<IActionResult> ViewRecord(int id)
        {
            try
            {

                var appointment = await appointmentService.GetEntityByIdAsync(id);
                if (appointment == null) return NotFound();


                var record = (await medicalRecordService.GetAllAsync()).FirstOrDefault(m => m.AppointmentId == appointment.Id);
                if (record == null) return NotFound("Record not found.");


                ViewBag.PatientName = appointment.FullName;
                ViewBag.ReasonForVisit = appointment.ReasonForVisit;
                ViewBag.VisitDate = appointment.AppointmentDate;

                return View(record);
            }
            catch (Exception ex)
            {

                _logger.LogError(ex, "Error Display patient record");
                TempData["ErrorMessage"] = "An error occurred while viewing patient record.";
                return RedirectToAction("Dashboard");
            }
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            try {
                var Doctors = await doctorService.GetAllAsync();

                return View(Doctors);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading doctors list for booking at {Time}", DateTime.UtcNow);
                TempData["ErrorMessage"] = "Unable to load the doctors list. Please try again later.";
                return View(new List<GetDoctorDetailsDTO>());
            }


        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int Id, string ReasonForVisit)
        {
            try
            {
                var doctor = await doctorService.GetEntityByIdAsync(Id);
                if (doctor == null) return NotFound();

                var userId = userManager.GetUserId(User);
                var patient = (await patientService.GetAllAsync()).FirstOrDefault(p => p.UserId == userId);

                if (patient == null)
                {
                    TempData["ErrorMessage"] = "You must have a complete profile to book.";
                    return RedirectToAction(nameof(MyAppointments));
                }

                var appointmentDTO = new CreateAppointmentDTO
                {
                    AppointmentDate = DateTime.UtcNow.AddDays(1),
                    AppointmentStatus = Status.Pending,
                    DoctorId = Id,
                    PatientId = patient.Id,
                    ReasonForVisit = ReasonForVisit
                };

                await appointmentService.AddAsync(appointmentDTO);
                TempData["SuccessMessage"] = "Your Appointment has been recorded successfully!";
                return RedirectToAction(nameof(MyAppointments));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating appointment for user {UserId}", userManager.GetUserId(User));
                TempData["ErrorMessage"] = "An error occurred while booking. Please try again.";
                return RedirectToAction(nameof(MyAppointments));
            }
        }

        [HttpGet]
        public async Task<IActionResult> Cancel(int id)
        {
            try
            {
                var appointment = await appointmentService.GetEntityByIdAsync(id);
                if (appointment == null) return NotFound();


                var userId = userManager.GetUserId(User);
                var patient = (await patientService.GetAllAsync()).FirstOrDefault(p => p.UserId == userId);

                if (appointment.PatientId != patient?.Id) return Forbid();

                if (appointment.AppointmentStatus == Status.Approved)
                {
                    TempData["ErrorMessage"] = "Cannot cancel an appointment that has already been approved.";
                    return RedirectToAction(nameof(MyAppointments));
                }

                await appointmentService.DeleteAsync(appointment);
                TempData["SuccessMessage"] = "Your appointment has been cancelled.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cancelling appointment {Id}", id);
                TempData["ErrorMessage"] = "An error occurred while cancelling your appointment.";
            }
            return RedirectToAction(nameof(MyAppointments));

        }
    }
}
