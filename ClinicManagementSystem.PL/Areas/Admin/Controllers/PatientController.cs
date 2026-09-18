using ClinicManagementSystem.BLL.DTOS;
using ClinicManagementSystem.BLL.DTOS.PatientDTOS;
using ClinicManagementSystem.BLL.Services;
using ClinicManagementSystem.BLL.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagementSystem.PL.Areas.Admin.Controllers
{

    [Area("Admin")] 
    [Authorize(Roles = "Admin")]
    public class PatientController(IPatientService patientService,UserManager<ClinicManagementSystem.DAL.presistence.models.User> userManager,ILogger<PatientController> _logger) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try {

                var Patient = await patientService.GetAllAsync();
                return View(Patient);
            }
            catch (Exception ex) {

                TempData["ErrorMessage"] = "An error occurred while loading Patients in Admin Dashboard";
                _logger.LogError(ex, "An unexpected error occurred while fetching the Patients list at {Time}", DateTime.UtcNow);
                return View(new List<GetPatientDetailsDTO>());
            }
           
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var PatientDto = await patientService.GetEntityByIdAsync(id);
                if (PatientDto is null)
                {
                    return NotFound();
                }

                return View(PatientDto);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An error occurred while loading Patient details.";
                _logger.LogError(ex, "An unexpected error occurred while fetching the Patient details at {Time}", DateTime.UtcNow);
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreatePatientDTO PatientDTO)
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
                    return View(PatientDTO);
                }

                if (string.IsNullOrWhiteSpace(PatientDTO.FullName))
                {
                    ModelState.AddModelError(nameof(PatientDTO.FullName), "Patient full name is required");
                    return View(PatientDTO);
                }

                if (string.IsNullOrWhiteSpace(PatientDTO.PhoneNumber))
                {
                    ModelState.AddModelError(nameof(PatientDTO.PhoneNumber), "Phone number is required");
                    return View(PatientDTO);
                }

                var existingPatients = await patientService.GetAllAsync();

                if (existingPatients.Any(p => p.PhoneNumber == PatientDTO.PhoneNumber))
                {
                    ModelState.AddModelError(nameof(PatientDTO.PhoneNumber), "This Patient PhoneNumber already exists in the system");
                    return View(PatientDTO);
                }

                if (existingPatients.Any(p => p.FullName == PatientDTO.FullName))
                {
                    ModelState.AddModelError(nameof(PatientDTO.FullName), "This Patient FullName already exists in the system");
                    return View(PatientDTO);
                }

                await patientService.AddAsync(PatientDTO);
                TempData["SuccessMessage"] = "Patient created successfully!";
                return RedirectToAction("Index");
            }
            catch (ArgumentNullException ex)
            {
                TempData["ErrorMessage"] = $"Validation error: {ex.Message}";
                _logger.LogError(ex, "Null argument error while creating patient");
                return View(PatientDTO);
            }
            catch (ArgumentException ex)
            {
                TempData["ErrorMessage"] = $"Invalid input: {ex.Message}";
                _logger.LogError(ex, "Argument error while creating patient: {Message}", ex.Message);
                return View(PatientDTO);
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = $"Operation failed: {ex.Message}";
                _logger.LogError(ex, "Invalid operation while creating patient: {Message}", ex.Message);
                return View(PatientDTO);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"An error occurred while creating the patient. Details: {ex.Message}";
                _logger.LogError(ex, "Unexpected error occurred while creating patient at {Time}. Error: {Message}", DateTime.UtcNow, ex.Message);
                return View(PatientDTO);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var existPatient = await patientService.GetEntityByIdAsync(id);
                if (existPatient is null)
                {

                    return NotFound();
                }

                return View(existPatient);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An error occurred while loading the Patient data. Please try again.";
                _logger.LogError(ex, "An unexpected error occurred while loading the Patient data at {Time}", DateTime.UtcNow);
                return RedirectToAction(nameof(Index));

            }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditPatientDTO PatientDTO)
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
                    return View(PatientDTO);
                }

                var existPatient = await patientService.GetEntityByIdAsync(PatientDTO.Id);
                if (existPatient is null)
                {
                    TempData["ErrorMessage"] = "Patient not found.";
                    return NotFound();
                }

                await patientService.UpdateAsync(PatientDTO);
                TempData["SuccessMessage"] = "Patient updated successfully!";
                return RedirectToAction("Index");
            }
            catch (ArgumentNullException ex)
            {
                TempData["ErrorMessage"] = $"Validation error: {ex.Message}";
                _logger.LogError(ex, "Null argument error while updating patient");
                return View(PatientDTO);
            }
            catch (ArgumentException ex)
            {
                TempData["ErrorMessage"] = $"Invalid input: {ex.Message}";
                _logger.LogError(ex, "Argument error while updating patient: {Message}", ex.Message);
                return View(PatientDTO);
            }
            catch (KeyNotFoundException ex)
            {
                TempData["ErrorMessage"] = $"Not found: {ex.Message}";
                _logger.LogError(ex, "Resource not found while updating patient: {Message}", ex.Message);
                return View(PatientDTO);
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = $"Operation failed: {ex.Message}";
                _logger.LogError(ex, "Invalid operation while updating patient: {Message}", ex.Message);
                return View(PatientDTO);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"An error occurred while updating the patient. Details: {ex.Message}";
                _logger.LogError(ex, "Unexpected error occurred while updating patient at {Time}. Error: {Message}", DateTime.UtcNow, ex.Message);
                return View(PatientDTO);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                if (id <= 0)
                {
                    TempData["ErrorMessage"] = "Invalid patient ID.";
                    return RedirectToAction("Index");
                }

                var existPatient = await patientService.GetEntityByIdAsync(id);
                if (existPatient is null)
                {
                    TempData["ErrorMessage"] = "Patient not found.";
                    return NotFound();
                }

                await patientService.DeleteAsync(existPatient);
                TempData["SuccessMessage"] = "Patient deleted successfully!";
                return RedirectToAction("Index");
            }
            catch (ArgumentException ex)
            {
                TempData["ErrorMessage"] = $"Invalid input: {ex.Message}";
                _logger.LogError(ex, "Argument error while deleting patient: {Message}", ex.Message);
                return RedirectToAction("Index");
            }
            catch (KeyNotFoundException ex)
            {
                TempData["ErrorMessage"] = "Patient not found.";
                _logger.LogError(ex, "Patient not found while attempting delete: {Message}", ex.Message);
                return RedirectToAction("Index");
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = $"Cannot delete: {ex.Message}";
                _logger.LogError(ex, "Cannot delete patient due to related data: {Message}", ex.Message);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Cannot delete this patient because they have scheduled appointments or related data.";
                _logger.LogError(ex, "Unexpected error while deleting patient at {Time}. Error: {Message}", DateTime.UtcNow, ex.Message);
                return RedirectToAction("Index");
            }
        }
    }
}
