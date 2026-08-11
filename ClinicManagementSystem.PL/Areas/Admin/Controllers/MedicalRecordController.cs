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
    public class MedicalRecordController(IMedicalRecordService medicalRecordService,ILogger<MedicalRecordController> _logger) : Controller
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
    }
}
