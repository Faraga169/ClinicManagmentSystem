using ClinicManagementSystem.BLL.DTOS;
using ClinicManagementSystem.BLL.DTOS.AppointmentDTOS;
using ClinicManagementSystem.BLL.Services.Interfaces;
using ClinicManagementSystem.DAL.presistence.Configurations;
using ClinicManagementSystem.DAL.presistence.models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ClinicManagementSystem.PL.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AppointmentController(IDoctorService doctorService,IAppointmentService appointmentService,ILogger<AppointmentController> _logger) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                var appointments = await appointmentService.GetAllAsync();
                var doctors = await doctorService.GetAllAsync();
                ViewBag.Doctors = new SelectList(doctors, "Id", "FullName");
                return View(appointments);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading appointment index at {Time}", DateTime.UtcNow);
                TempData["ErrorMessage"] = "Failed to load appointment dashboard.";
                return View(new List<GetAppointmentDetailsDTO>());
            }
        }

        [HttpPost]
        public async Task<IActionResult> Index(int? DoctorId, Status? AppointmentStatus)
        {
            try
            {
                var appointments = await appointmentService.GetAllAsync();

                if (DoctorId.HasValue)
                    appointments = appointments.Where(a => a.DoctorId == DoctorId.Value);

                if (AppointmentStatus.HasValue)
                    appointments = appointments.Where(a => a.AppointmentStatus == AppointmentStatus.Value);

                var doctors = await doctorService.GetAllAsync();
                ViewBag.Doctors = new SelectList(doctors, "Id", "FullName", DoctorId);

                return View(appointments);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during appointment filtering at {Time}", DateTime.UtcNow);
                TempData["ErrorMessage"] = "Failed to apply filters.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var app = await appointmentService.GetEntityByIdAsync(id);
                if (app == null)
                {
                    return NotFound("Appointment not found.");
                   
                }
                return View(app);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching details for appointment ID: {Id} at {Time}", id, DateTime.UtcNow);
                TempData["ErrorMessage"] = "An error occurred while loading details.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var app = await appointmentService.GetEntityByIdAsync(id);
                if (app == null)
                {
                    return NotFound("Appointment not found.");
                   
                }
                return View(app);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading edit view for appointment ID: {Id} at {Time}", id, DateTime.UtcNow);
                TempData["ErrorMessage"] = "An error occurred while loading edit page.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditAppointmentDTO appointmentDTO)
        {
            if (!ModelState.IsValid) 
                return View(appointmentDTO);

            try
            {
                await appointmentService.UpdateAsync(appointmentDTO);
                TempData["SuccessMessage"] = "Appointment updated successfully!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating appointment ID: {Id} at {Time}", appointmentDTO.Id, DateTime.UtcNow);
                TempData["ErrorMessage"] = "Something went wrong while updating the appointment.";
                return View(appointmentDTO);
            }
        }
    }
}
