using System.Net.NetworkInformation;
using ClinicManagementSystem.BLL.DTOS;
using ClinicManagementSystem.BLL.DTOS.AppointmentDTOS;
using ClinicManagementSystem.BLL.DTOS.MedicalRecordDTOS;
using ClinicManagementSystem.BLL.Services;
using ClinicManagementSystem.BLL.Services.Interfaces;
using ClinicManagementSystem.DAL.presistence.models;
using ClinicManagementSystem.PL.Areas.Doctor.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ClinicManagementSystem.PL.Areas.Admin.Controllers
{

    [Area("Doctor")]
    [Authorize(Roles = "Doctor")]
    public class DoctorRoleController(IDoctorService doctorService,UserManager<ClinicManagementSystem.DAL.presistence.models.User> userManager,IAppointmentService appointmentService,IMedicalRecordService medicalRecordService,ILogger<DoctorRoleController> _logger) : Controller
    {

        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            try
            {
                var userId = userManager.GetUserId(User);
                var doctor = (await doctorService.GetAllAsync()).FirstOrDefault(d => d.UserId == userId);

                if (doctor == null) return NotFound();


                var allAppointments = await appointmentService.GetAllAsync();
                var doctorAppointments = allAppointments.Where(a => a.DoctorId == doctor.Id).ToList();

                var dashboardVM = new DoctorDashboardVM
                {
                    PendingAppointments = doctorAppointments.Count(s => s.AppointmentStatus == Status.Pending),
                    ApprovedAppointments = doctorAppointments.Count(s => s.AppointmentStatus == Status.Approved),
                    CompletedAppointments = doctorAppointments.Count(s => s.AppointmentStatus == Status.Completed),

                    TotalPatients = doctorAppointments.Select(a => a.PatientId).Distinct().Count()
                };

                return View(dashboardVM);
            }

            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading dashboard for User {UserId}", userManager.GetUserId(User));
                return RedirectToAction("Dashboard");
            }


        }

        [HttpGet]
        public async Task<IActionResult> Appointments()
        {

            try
            {
                var userId = userManager.GetUserId(User);
                var doctor = (await doctorService.GetAllAsync()).FirstOrDefault(d => d.UserId == userId);

                if (doctor == null) return NotFound();


                var allAppointments = await appointmentService.GetAllAsync();
                var doctorAppointments = allAppointments.Where(a => a.DoctorId == doctor.Id).ToList();
                return View(doctorAppointments);

            }


            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading appointments list");
                TempData["ErrorMessage"] = "An error occurred while loading doctor Appointments .";
                return RedirectToAction("Dashboard");
            }
        }

        [HttpGet]
        public async Task<IActionResult> ChangeStatus(Status status, int id)
        {
            try
            {
                if (id <= 0)
                {
                    TempData["ErrorMessage"] = "Invalid appointment ID.";
                    return RedirectToAction("Appointments");
                }

                var Appointment = await appointmentService.GetEntityByIdAsync(id);
                if (Appointment == null)
                    return NotFound();

                var EditAppointmentDto = new EditAppointmentDTO()
                {
                    Id = id,
                    AppointmentStatus = status,
                    DoctorId = Appointment.DoctorId,
                    PatientId = Appointment.PatientId,
                    ReasonForVisit = Appointment.ReasonForVisit
                };

                await appointmentService.UpdateAsync(EditAppointmentDto);
                TempData["SuccessMessage"] = $"Appointment status has been updated to {status} successfully.";
                return RedirectToAction("Appointments");
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogError(ex, "Appointment not found with ID {Id}", id);
                TempData["ErrorMessage"] = "Appointment not found.";
                return RedirectToAction("Appointments");
            }
            catch (ArgumentException ex)
            {
                _logger.LogError(ex, "Invalid argument when changing status for appointment {Id}", id);
                TempData["ErrorMessage"] = "Invalid appointment data.";
                return RedirectToAction("Dashboard");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error changing status for appointment {Id}", id);
                TempData["ErrorMessage"] = "An error occurred while updating appointment status.";
                return RedirectToAction("Dashboard");
            }
        }




        [HttpGet]
        public async Task<IActionResult> CreateMedicalRecord(int id)
        {
            try
            {
                if (id <= 0)
                {
                    TempData["ErrorMessage"] = "Invalid appointment ID.";
                    return RedirectToAction("Appointments");
                }

                var Appointment = await appointmentService.GetEntityByIdAsync(id);
                if (Appointment == null)
                {
                    TempData["ErrorMessage"] = "Appointment not found.";
                    return RedirectToAction("Appointments");
                }

                ViewBag.PatientName = Appointment.FullName;
                ViewBag.ReasonForVisit = Appointment.ReasonForVisit;
                var model = new GetMedicalRecordDetailsDTO { AppointmentId = id };
                return View(model);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogError(ex, "Appointment not found with ID {Id}", id);
                TempData["ErrorMessage"] = "Appointment not found.";
                return RedirectToAction("Appointments");
            }
            catch (ArgumentException ex)
            {
                _logger.LogError(ex, "Invalid argument when loading medical record form");
                TempData["ErrorMessage"] = "Invalid appointment ID.";
                return RedirectToAction("Dashboard");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error displaying medical record form");
                TempData["ErrorMessage"] = "An error occurred while loading the form.";
                return RedirectToAction("Dashboard");
            }
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateMedicalRecord(CreateMedicalRecordDTO MedicalRecordDTO)
        {
            try
            {
                if (MedicalRecordDTO == null)
                {
                    TempData["ErrorMessage"] = "Medical record data is required.";
                    return RedirectToAction("Dashboard");
                }

                if (ModelState.IsValid)
                {
                    await medicalRecordService.AddAsync(MedicalRecordDTO);

                    var appointment = await appointmentService.GetEntityByIdAsync(MedicalRecordDTO.AppointmentId);
                    if (appointment == null)
                    {
                        TempData["ErrorMessage"] = "Associated appointment not found.";
                        return RedirectToAction("Dashboard");
                    }

                    var EditAppointmentDto = new EditAppointmentDTO()
                    {
                        Id = MedicalRecordDTO.AppointmentId,
                        AppointmentStatus = Status.Completed,
                        DoctorId = appointment.DoctorId,
                        PatientId = appointment.PatientId,
                        ReasonForVisit = appointment.ReasonForVisit
                    };

                    await appointmentService.UpdateAsync(EditAppointmentDto);
                    TempData["SuccessMessage"] = "Medical record created and appointment marked as completed successfully.";
                    return RedirectToAction("Appointments");
                }

                return View(MedicalRecordDTO);
            }
            catch (ArgumentNullException ex)
            {
                _logger.LogError(ex, "Null argument when creating medical record");
                TempData["ErrorMessage"] = "Medical record data cannot be empty.";
                return View(MedicalRecordDTO);
            }
            catch (ArgumentException ex)
            {
                _logger.LogError(ex, "Invalid argument when creating medical record");
                TempData["ErrorMessage"] = $"Invalid data: {ex.Message}";
                return View(MedicalRecordDTO);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogError(ex, "Appointment not found when creating medical record");
                TempData["ErrorMessage"] = "Associated appointment not found.";
                return RedirectToAction("Dashboard");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating medical record");
                TempData["ErrorMessage"] = "An error occurred while creating the medical record. Please try again.";
                return RedirectToAction("Dashboard");
            }
        }

        [HttpGet]
        public async Task<IActionResult> ViewRecord(int id)
        {
            try
            {
                if (id <= 0)
                {
                    TempData["ErrorMessage"] = "Invalid appointment ID.";
                    return RedirectToAction("MedicalRecords");
                }

                var appointment = await appointmentService.GetEntityByIdAsync(id);
                if (appointment == null)
                {
                    TempData["ErrorMessage"] = "Appointment not found.";
                    return RedirectToAction("MedicalRecords");
                }

                var record = (await medicalRecordService.GetAllAsync()).FirstOrDefault(m => m.AppointmentId == appointment.Id);
                if (record == null)
                {
                    TempData["ErrorMessage"] = "Medical record not found for this appointment.";
                    return RedirectToAction("MedicalRecords");
                }

                ViewBag.PatientName = appointment.FullName;
                ViewBag.ReasonForVisit = appointment.ReasonForVisit;
                ViewBag.VisitDate = appointment.AppointmentDate;

                return View(record);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogError(ex, "Record not found for appointment {Id}", id);
                TempData["ErrorMessage"] = "Medical record not found.";
                return RedirectToAction("MedicalRecords");
            }
            catch (ArgumentException ex)
            {
                _logger.LogError(ex, "Invalid argument when viewing record for appointment {Id}", id);
                TempData["ErrorMessage"] = "Invalid appointment ID.";
                return RedirectToAction("Dashboard");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error displaying patient record");
                TempData["ErrorMessage"] = "An error occurred while viewing the patient record.";
                return RedirectToAction("Dashboard");
            }
        }


        [HttpGet]
        public async Task<IActionResult> MedicalRecords()
        {
            try
            {
                var userId = userManager.GetUserId(User);
                var doctor = (await doctorService.GetAllAsync()).FirstOrDefault(d => d.UserId == userId);

                if (doctor == null) return NotFound();


                var appointmentIds = (await appointmentService.GetAllAsync())
                                        .Where(a => a.DoctorId == doctor.Id)
                                        .Select(a => a.Id)
                                        .ToList();


                var medicalRecords = (await medicalRecordService.GetAllAsync())
                                        .Where(m => appointmentIds.Contains(m.AppointmentId))
                                        .ToList();


                return View(medicalRecords);
            }
            catch (Exception ex)
            {

                _logger.LogError(ex, "Error Display medical records");
                TempData["ErrorMessage"] = "An error occurred while loading medical records.";
                return RedirectToAction("Dashboard");
            }
        }



    }

      


        
    }

