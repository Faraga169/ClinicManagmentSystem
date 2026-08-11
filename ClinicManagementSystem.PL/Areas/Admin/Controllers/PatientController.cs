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
                var existingUser = await patientService.GetAllAsync();

                if (existingUser.Any(p=>p.PhoneNumber==PatientDTO.PhoneNumber))
                {
                    ModelState.AddModelError("", "This Patient PhoneNumber is Already exist in System");
                    return View(PatientDTO);
                }

                if (existingUser.Any(p => p.FullName == PatientDTO.FullName))
                {
                    ModelState.AddModelError("", "This Patient FullName is Already exist in System");
                    return View(PatientDTO);
                }

                if (ModelState.IsValid)
                {
                    await patientService.AddAsync(PatientDTO);
                    TempData["SuccessMessage"] = "Patient Created successfully!";
                    return RedirectToAction("Index");

                }

                return View(PatientDTO);

            }

            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An error occurred while Creating the Patient data. Please try again.";
                _logger.LogError(ex, "An unexpected error occurred while  Creating the Patient data at {Time}", DateTime.UtcNow);
                return RedirectToAction("Index");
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
                var existPatient = await patientService.GetEntityByIdAsync(PatientDTO.Id);
                if (existPatient is null)
                {

                    return NotFound();
                }

                var existingUser = await patientService.GetAllAsync();

                
                if (ModelState.IsValid)
                {
                    await patientService.UpdateAsync(PatientDTO);
                    TempData["SuccessMessage"] = "Patient Edit successfully!";
                    return RedirectToAction("Index");

                }



                return View(PatientDTO);
            }

            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Something Went wrong while Editing Patient Please try again later!!";
                _logger.LogError(ex, "An unexpected error occurred while Editing Patient data at {Time}", DateTime.UtcNow);
                return RedirectToAction("Index");
            }
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {

                var existPatient = await patientService.GetEntityByIdAsync(id);
                if (existPatient is null)
                {

                    return NotFound();
                }

                await patientService.DeleteAsync(existPatient);
                TempData["SuccessMessage"] = "Patient deleted successfully!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Cannot delete this Patient because they have scheduled appointments or related data.";
                _logger.LogError(ex, "An unexpected error occurred while Deleting Patient data at {Time}", DateTime.UtcNow);
                return RedirectToAction(nameof(Index));
            }


        }
    }
}
