using System.Numerics;
using ClinicManagementSystem.BLL.Common.Services.AttachmentService;
using ClinicManagementSystem.BLL.DTOS;
using ClinicManagementSystem.BLL.DTOS.DoctorDTOS;
using ClinicManagementSystem.BLL.Services.Interfaces;
using ClinicManagementSystem.DAL.presistence.models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ClinicManagementSystem.PL.Areas.Admin.Controllers
{

    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DoctorController(IDoctorService doctorService,UserManager<ClinicManagementSystem.DAL.presistence.models.User> userManager,ILogger<DoctorController> _logger) : Controller
    {

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var Doctor = await doctorService.GetAllAsync();
            try {
              
                return View(Doctor);
            }
            catch (Exception ex) {

                TempData["ErrorMessage"] = "An error occurred while loading doctors in Admin Dashboard";
                _logger.LogError(ex, "An unexpected error occurred while fetching the doctor list at {Time}", DateTime.UtcNow);
                return View(new List<GetDoctorDetailsDTO>());

            }
          
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var doctorDto = await doctorService.GetEntityByIdAsync(id);
                if (doctorDto is null)
                {
                    return NotFound();
                }

                return View(doctorDto);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An error occurred while loading doctor details.";
                _logger.LogError(ex, "An unexpected error occurred while fetching the doctor details at {Time}", DateTime.UtcNow);
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        public  IActionResult Create() {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateDoctorDTO doctorDTO) {

            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors);
                    foreach (var error in errors)
                    {
                        _logger.LogWarning("Validation Error: {ErrorMessage}", error.ErrorMessage);
                    }
                    return View(doctorDTO);
                }

                var existingUser = await userManager.FindByEmailAsync(doctorDTO.FullName.Replace(" ", "") + "@gmail.com");

                if (existingUser != null)
                {
                    ModelState.AddModelError("", "This Doctor email already exists in the system. Please use a different name.");
                    TempData["ErrorMessage"] = "Doctor with this name already exists.";
                    return View(doctorDTO);
                }

                // Call service to create doctor
                await doctorService.AddAsync(doctorDTO);

                TempData["SuccessMessage"] = "Doctor created successfully!";
                return RedirectToAction("Index");
            }
            catch (ArgumentNullException ex)
            {
                TempData["ErrorMessage"] = $"Validation error: {ex.Message}";
                _logger.LogError(ex, "Null argument error while creating doctor");
                return View(doctorDTO);
            }
            catch (ArgumentException ex)
            {
                TempData["ErrorMessage"] = $"Invalid input: {ex.Message}";
                _logger.LogError(ex, "Argument error while creating doctor: {Message}", ex.Message);
                return View(doctorDTO);
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = $"Operation failed: {ex.Message}";
                _logger.LogError(ex, "Invalid operation while creating doctor: {Message}", ex.Message);
                return View(doctorDTO);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"An error occurred while creating the doctor. Details: {ex.Message}";
                _logger.LogError(ex, "Unexpected error occurred while creating doctor at {Time}. Error: {Message}", DateTime.UtcNow, ex.Message);
                return View(doctorDTO);
            }

        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var existdoctor = await doctorService.GetEntityByIdAsync(id);
                if (existdoctor is null)
                {

                    return NotFound();
                }
             
                return View(existdoctor);
            }
            catch (Exception ex) {
                TempData["ErrorMessage"] = "An error occurred while loading the doctor data. Please try again.";
                _logger.LogError(ex, "An unexpected error occurred while fetching the doctor data at {Time}", DateTime.UtcNow);
                return RedirectToAction(nameof(Index));
            
        }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditDoctorDTO doctorDTO)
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
                    return View(doctorDTO);
                }

                var existdoctor = await doctorService.GetEntityByIdAsync(doctorDTO.Id);
                if (existdoctor is null)
                {
                    TempData["ErrorMessage"] = "Doctor not found.";
                    return NotFound();
                }

                await doctorService.UpdateAsync(doctorDTO);
                TempData["SuccessMessage"] = "Doctor updated successfully!";
                return RedirectToAction("Index");
            }
            catch (ArgumentNullException ex)
            {
                TempData["ErrorMessage"] = $"Validation error: {ex.Message}";
                _logger.LogError(ex, "Null argument error while updating doctor");
                return View(doctorDTO);
            }
            catch (ArgumentException ex)
            {
                TempData["ErrorMessage"] = $"Invalid input: {ex.Message}";
                _logger.LogError(ex, "Argument error while updating doctor: {Message}", ex.Message);
                return View(doctorDTO);
            }
            catch (KeyNotFoundException ex)
            {
                TempData["ErrorMessage"] = $"Not found: {ex.Message}";
                _logger.LogError(ex, "Resource not found while updating doctor: {Message}", ex.Message);
                return View(doctorDTO);
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = $"Operation failed: {ex.Message}";
                _logger.LogError(ex, "Invalid operation while updating doctor: {Message}", ex.Message);
                return View(doctorDTO);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"An error occurred while updating the doctor. Details: {ex.Message}";
                _logger.LogError(ex, "Unexpected error occurred while updating doctor at {Time}. Error: {Message}", DateTime.UtcNow, ex.Message);
                return View(doctorDTO);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                if (id <= 0)
                {
                    TempData["ErrorMessage"] = "Invalid doctor ID.";
                    return RedirectToAction("Index");
                }

                var existDoctor = await doctorService.GetEntityByIdAsync(id);
                if (existDoctor is null)
                {
                    TempData["ErrorMessage"] = "Doctor not found.";
                    return NotFound();
                }

                await doctorService.DeleteAsync(existDoctor);
                TempData["SuccessMessage"] = "Doctor deleted successfully!";
                return RedirectToAction("Index");
            }
            catch (ArgumentException ex)
            {
                TempData["ErrorMessage"] = $"Invalid input: {ex.Message}";
                _logger.LogError(ex, "Argument error while deleting doctor: {Message}", ex.Message);
                return RedirectToAction("Index");
            }
            catch (KeyNotFoundException ex)
            {
                TempData["ErrorMessage"] = "Doctor not found.";
                _logger.LogError(ex, "Doctor not found while attempting delete: {Message}", ex.Message);
                return RedirectToAction("Index");
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = $"Cannot delete: {ex.Message}";
                _logger.LogError(ex, "Cannot delete doctor due to related data: {Message}", ex.Message);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Cannot delete this doctor because they have scheduled appointments or related data.";
                _logger.LogError(ex, "Unexpected error while deleting doctor at {Time}. Error: {Message}", DateTime.UtcNow, ex.Message);
                return RedirectToAction("Index");
            }
        }
    }
}
