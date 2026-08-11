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
                var existingUser = await userManager.FindByEmailAsync(doctorDTO.FullName.Replace(" ", "") + "@gmail.com");

                if (existingUser != null)
                {
                    ModelState.AddModelError("", "This Doctor is Already exist in System");
                    return View(doctorDTO);
                }

                if (ModelState.IsValid)
                {
                   
                    await doctorService.AddAsync(doctorDTO);
                   
                    TempData["SuccessMessage"] = "Doctor Created successfully!";
                    return RedirectToAction("Index");

                }

                return View(doctorDTO);

            }

            catch (Exception ex) {
                TempData["ErrorMessage"] = "An error occurred while Creating the doctor data. Please try again.";
                _logger.LogError(ex, "An unexpected error occurred while Creating the doctor  at {Time}", DateTime.UtcNow);
                return RedirectToAction("Index");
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
                var existdoctor = await doctorService.GetEntityByIdAsync(doctorDTO.Id);
                if (existdoctor is null)
                {

                    return NotFound();
                }

                if (ModelState.IsValid)
                {
                    await doctorService.UpdateAsync(doctorDTO);
                    TempData["SuccessMessage"] = "Doctor Edit successfully!";
                    return RedirectToAction("Index");
                }
                return View(doctorDTO);
            }

            catch (Exception ex) {
                TempData["ErrorMessage"] = "Something Went wrong while Editing Please try again later!!";
                _logger.LogError(ex, "An unexpected error occurred while  Editing the doctor  at {Time}", DateTime.UtcNow);
                return RedirectToAction("Index");
            }
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {

                var existDoctor = await doctorService.GetEntityByIdAsync(id);
                if (existDoctor is null)
                {

                    return NotFound();
                }

                await doctorService.DeleteAsync(existDoctor);
                TempData["SuccessMessage"] = "Doctor deleted successfully!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
               
                TempData["ErrorMessage"] = "Cannot delete this doctor because they have scheduled appointments or related data.";
                _logger.LogError(ex, "An unexpected error occurred while  Deleting the doctor  at {Time}", DateTime.UtcNow);
                return RedirectToAction(nameof(Index));
            }


        }
    }
}
