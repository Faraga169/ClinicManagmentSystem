using ClinicManagementSystem.BLL.DTOS;
using ClinicManagementSystem.BLL.DTOS.MedicalRecordDTOS;
using ClinicManagementSystem.BLL.Services;
using ClinicManagementSystem.BLL.Services.Interfaces;
using ClinicManagementSystem.DAL.presistence.models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagementSystem.PL.Areas.Admin.Controllers
{

    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class MedicalRecordController(IMedicalRecordService medicalRecordService, IAppointmentService appointmentService, ILogger<MedicalRecordController> _logger) : Controller
    {

        [HttpGet]
        public async Task<IActionResult> Index(string? patientName = null)
        {
            try
            {
                var records = await medicalRecordService.GetAllAsync();

                if (!string.IsNullOrEmpty(patientName))
                {
                    records = records.Where(m => m.PatientName.Contains(patientName, StringComparison.OrdinalIgnoreCase));
                }

                return View(records);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while loading Medical Records at {Time}", DateTime.UtcNow);
                TempData["ErrorMessage"] = "Failed to load medical records.";
                return View(new List<GetMedicalRecordDetailsDTO>());
            }
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var record = await medicalRecordService.GetEntityByIdAsync(id);
                if (record == null)
                {
                    TempData["ErrorMessage"] = "Medical record not found.";
                    return RedirectToAction(nameof(Index));
                }

                return View(record);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching details for medical record ID: {Id} at {Time}", id, DateTime.UtcNow);
                TempData["ErrorMessage"] = "An error occurred while loading record details.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            try
            {
                return View(new CreateMedicalRecordDTO());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading create medical record form at {Time}", DateTime.UtcNow);
                TempData["ErrorMessage"] = "Failed to load the form. Please try again.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMedicalRecordDTO medicalRecordDTO)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors);
                    foreach (var error in errors)
                    {
                        _logger.LogWarning("Validation Error: {ErrorMessage}", error.ErrorMessage);
                    }
                    return View(medicalRecordDTO);
                }

                if (medicalRecordDTO.AppointmentId <= 0)
                {
                    ModelState.AddModelError(nameof(medicalRecordDTO.AppointmentId), "Valid appointment ID is required.");
                    return View(medicalRecordDTO);
                }

                var appointment = await appointmentService.GetEntityByIdAsync(medicalRecordDTO.AppointmentId);
                if (appointment == null)
                {
                    ModelState.AddModelError("", "Selected appointment not found.");
                    return View(medicalRecordDTO);
                }

                await medicalRecordService.AddAsync(medicalRecordDTO);
                TempData["SuccessMessage"] = "Medical record created successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentNullException ex)
            {
                TempData["ErrorMessage"] = $"Validation error: {ex.Message}";
                _logger.LogError(ex, "Null argument error while creating medical record");
                return View(medicalRecordDTO);
            }
            catch (ArgumentException ex)
            {
                TempData["ErrorMessage"] = $"Invalid input: {ex.Message}";
                _logger.LogError(ex, "Argument error while creating medical record: {Message}", ex.Message);
                return View(medicalRecordDTO);
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = $"Operation failed: {ex.Message}";
                _logger.LogError(ex, "Invalid operation while creating medical record: {Message}", ex.Message);
                return View(medicalRecordDTO);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"An error occurred while creating the medical record. Details: {ex.Message}";
                _logger.LogError(ex, "Unexpected error occurred while creating medical record at {Time}. Error: {Message}", DateTime.UtcNow, ex.Message);
                return View(medicalRecordDTO);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                if (id <= 0)
                {
                    TempData["ErrorMessage"] = "Invalid medical record ID.";
                    return RedirectToAction(nameof(Index));
                }

                var record = await medicalRecordService.GetEntityByIdAsync(id);
                if (record == null)
                {
                    TempData["ErrorMessage"] = "Medical record not found.";
                    return RedirectToAction(nameof(Index));
                }

                var editDTO = new EditMedicalRecordDTO
                {
                    Id = record.ID,
                    Diagnosis = record.Diagnosis,
                    Prescription = record.Prescription,
                    AppointmentId = record.AppointmentId,
                    CreatedAt = record.CreatedAt
                };

                return View(editDTO);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading edit form for medical record ID: {Id} at {Time}", id, DateTime.UtcNow);
                TempData["ErrorMessage"] = "An error occurred while loading the edit form.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditMedicalRecordDTO medicalRecordDTO)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors);
                    foreach (var error in errors)
                    {
                        _logger.LogWarning("Validation Error: {ErrorMessage}", error.ErrorMessage);
                    }
                    return View(medicalRecordDTO);
                }

                var existingRecord = await medicalRecordService.GetEntityByIdAsync(medicalRecordDTO.Id);
                if (existingRecord == null)
                {
                    TempData["ErrorMessage"] = "Medical record not found.";
                    return RedirectToAction(nameof(Index));
                }

                await medicalRecordService.UpdateAsync(medicalRecordDTO);
                TempData["SuccessMessage"] = "Medical record updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentNullException ex)
            {
                TempData["ErrorMessage"] = $"Validation error: {ex.Message}";
                _logger.LogError(ex, "Null argument error while updating medical record");
                return View(medicalRecordDTO);
            }
            catch (ArgumentException ex)
            {
                TempData["ErrorMessage"] = $"Invalid input: {ex.Message}";
                _logger.LogError(ex, "Argument error while updating medical record: {Message}", ex.Message);
                return View(medicalRecordDTO);
            }
            catch (KeyNotFoundException ex)
            {
                TempData["ErrorMessage"] = $"Not found: {ex.Message}";
                _logger.LogError(ex, "Resource not found while updating medical record: {Message}", ex.Message);
                return View(medicalRecordDTO);
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = $"Operation failed: {ex.Message}";
                _logger.LogError(ex, "Invalid operation while updating medical record: {Message}", ex.Message);
                return View(medicalRecordDTO);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"An error occurred while updating the medical record. Details: {ex.Message}";
                _logger.LogError(ex, "Unexpected error occurred while updating medical record at {Time}. Error: {Message}", DateTime.UtcNow, ex.Message);
                return View(medicalRecordDTO);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                if (id <= 0)
                {
                    TempData["ErrorMessage"] = "Invalid medical record ID.";
                    return RedirectToAction(nameof(Index));
                }

                var record = await medicalRecordService.GetEntityByIdAsync(id);
                if (record == null)
                {
                    TempData["ErrorMessage"] = "Medical record not found.";
                    return RedirectToAction(nameof(Index));
                }

                await medicalRecordService.DeleteAsync(record);
                TempData["SuccessMessage"] = "Medical record deleted successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                TempData["ErrorMessage"] = $"Invalid input: {ex.Message}";
                _logger.LogError(ex, "Argument error while deleting medical record: {Message}", ex.Message);
                return RedirectToAction(nameof(Index));
            }
            catch (KeyNotFoundException ex)
            {
                TempData["ErrorMessage"] = "Medical record not found.";
                _logger.LogError(ex, "Medical record not found while attempting delete: {Message}", ex.Message);
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = $"Cannot delete: {ex.Message}";
                _logger.LogError(ex, "Cannot delete medical record due to related data: {Message}", ex.Message);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Cannot delete this medical record due to related data.";
                _logger.LogError(ex, "Unexpected error while deleting medical record at {Time}. Error: {Message}", DateTime.UtcNow, ex.Message);
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
