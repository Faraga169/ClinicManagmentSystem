
using System.Security.Claims;
using ClinicManagementSystem.BLL.DTOS;
using ClinicManagementSystem.BLL.DTOS.PatientDTOS;
using ClinicManagementSystem.BLL.Services.Interfaces;
using ClinicManagementSystem.DAL.presistence.models;
using ClinicManagementSystem.PL.Areas.Guest.ViewModel;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagementSystem.PL.Areas.Guest.Controllers
{

    [Area("Guest")]
    public class GuestController(UserManager<ClinicManagementSystem.DAL.presistence.models.User> userManager,IPatientService patientService,SignInManager<ClinicManagementSystem.DAL.presistence.models.User> signInManager,RoleManager<IdentityRole> roleManager) : Controller
    {
        [HttpGet]
        public IActionResult SignUp()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> SignUp(SignUpViewModel userviewmodel)
        {
            if (!ModelState.IsValid)
            {
                return View(userviewmodel);
            }

            try
            {
                // Validate required fields
                if (string.IsNullOrWhiteSpace(userviewmodel.FullName))
                {
                    ModelState.AddModelError(nameof(userviewmodel.FullName), "Full Name is required");
                    return View(userviewmodel);
                }

                if (string.IsNullOrWhiteSpace(userviewmodel.Password))
                {
                    ModelState.AddModelError(nameof(userviewmodel.Password), "Password is required");
                    return View(userviewmodel);
                }

                if (string.IsNullOrWhiteSpace(userviewmodel.PhoneNumber))
                {
                    ModelState.AddModelError(nameof(userviewmodel.PhoneNumber), "Phone Number is required");
                    return View(userviewmodel);
                }

                var email = userviewmodel.FullName.Trim() + "@gmail.com";
                var existingUser = await userManager.FindByEmailAsync(email);

                if (existingUser != null)
                {
                    ModelState.AddModelError("", "This user name (or email) is already taken.");
                    return View(userviewmodel);
                }

                var user = new ClinicManagementSystem.DAL.presistence.models.User()
                {
                    FirstName = userviewmodel.FullName.Trim(),
                    LastName = userviewmodel.FullName.Trim(),
                    UserName = userviewmodel.FullName.Trim(),
                    PhoneNumber = userviewmodel.PhoneNumber.Trim(),
                    Gender = userviewmodel.Gender,
                    Email = email,
                    RoleName = "Patient"
                };

                var userCreateResult = await userManager.CreateAsync(user, userviewmodel.Password.Trim());

                if (!userCreateResult.Succeeded)
                {
                    foreach (var error in userCreateResult.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                    return View(userviewmodel);
                }

                // Ensure Patient role exists
                if (!await roleManager.RoleExistsAsync("Patient"))
                {
                    await roleManager.CreateAsync(new IdentityRole("Patient"));
                }

                // Add user to Patient role
                await userManager.AddToRoleAsync(user, "Patient");

                // Create patient record
                var patientDTO = new CreatePatientDTO()
                {
                    FullName = userviewmodel.FullName,
                    PhoneNumber = userviewmodel.PhoneNumber,
                    Gender = userviewmodel.Gender,
                    DateofBirth = userviewmodel.DateofBirth,
                    UserId = user.Id
                };

                await patientService.AddAsync(patientDTO);

                TempData["SuccessMessage"] = "Registration successful! Please login.";
                return RedirectToAction("Login");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"An error occurred: {ex.Message}");
                return View(userviewmodel);
            }
        }


        [HttpGet]
        public IActionResult Login() {

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel loginViewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(loginViewModel);
            }

            try
            {
                // Validate required fields
                if (string.IsNullOrWhiteSpace(loginViewModel.FullName))
                {
                    ModelState.AddModelError(nameof(loginViewModel.FullName), "Username is required");
                    return View(loginViewModel);
                }

                if (string.IsNullOrWhiteSpace(loginViewModel.Password))
                {
                    ModelState.AddModelError(nameof(loginViewModel.Password), "Password is required");
                    return View(loginViewModel);
                }

                var email = loginViewModel.FullName.Trim() + "@gmail.com";
                var userexist = await userManager.FindByEmailAsync(email);

                if (userexist == null)
                {
                    ModelState.AddModelError("", "Invalid username or password. Please try again or register.");
                    return View(loginViewModel);
                }

                var userpassword = await userManager.CheckPasswordAsync(userexist, loginViewModel.Password.Trim());
                if (!userpassword)
                {
                    ModelState.AddModelError("", "Invalid username or password. Please try again.");
                    return View(loginViewModel);
                }

                var usersignin = await signInManager.PasswordSignInAsync(userexist, loginViewModel.Password.Trim(), loginViewModel.RememberMe, false);
                if (!usersignin.Succeeded)
                {
                    ModelState.AddModelError("", "Sign in failed. Please try again.");
                    return View(loginViewModel);
                }

                TempData["SuccessMessage"] = "Login Successfully!";

                // Get user roles to determine redirect
                var userRoles = await userManager.GetRolesAsync(userexist);
                var primaryRole = userRoles.FirstOrDefault() ?? userexist.RoleName ?? "Patient";

                switch (primaryRole)
                {
                    case "Admin":
                        return RedirectToAction("Index", "Doctor", new { area = "Admin" });

                    case "Doctor":
                        return RedirectToAction("Dashboard", "DoctorRole", new { area = "Doctor" });

                    case "Patient":
                    default:
                        return RedirectToAction("MyAppointments", "Appointment", new { area = "Patient" });
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"An error occurred during login: {ex.Message}");
                return View(loginViewModel);
            }
        }

        public IActionResult AccessDenied()
        {

            return View(); 
        }

        [HttpGet]
        public new async Task<IActionResult> LogOut()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }

    }
}
