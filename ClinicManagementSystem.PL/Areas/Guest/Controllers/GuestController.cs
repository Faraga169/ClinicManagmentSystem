
using System.Security.Claims;
using ClinicManagementSystem.BLL.DTOS;
using ClinicManagementSystem.BLL.DTOS.PatientDTOS;
using ClinicManagementSystem.BLL.Services.Interfaces;
using ClinicManagementSystem.DAL.presistence.models;
using ClinicManagementSystem.PL.Areas.Guest.ViewModel;
using ClinicManagementSystem.PL.Areas.User.ViewModel;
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
            var email = userviewmodel.FullName + "@gmail.com";
            var existingUser = await userManager.FindByEmailAsync(email);

            
            if (existingUser != null)
            {
                ModelState.AddModelError("", "This user name (or email) is already taken.");
                return View(userviewmodel); 
            }

            if (ModelState.IsValid) {

                var user = new ClinicManagementSystem.DAL.presistence.models.User()
                {
                    FirstName = "No Name",
                    LastName = "No Name",
                    UserName = userviewmodel.FullName,
                    PhoneNumber = userviewmodel.PhoneNumber,
                    Gender = userviewmodel.Gender,
                    Email = userviewmodel.FullName + "@gmail.com",
                    RoleName = "Patient"
                };

                if (user is not null)
                {

                    var usersignup = await userManager.CreateAsync(user, userviewmodel.Password);

                    if (!usersignup.Succeeded)
                    {

                        foreach (var Error in usersignup.Errors)
                        {

                            ModelState.AddModelError("", Error.Description);
                        }
                        return View(userviewmodel);
                    }
                    var patientDTO = new CreatePatientDTO()
                    {

                        FullName = userviewmodel.FullName,
                        PhoneNumber = userviewmodel.PhoneNumber,
                        Gender = userviewmodel.Gender,
                        DateofBirth = userviewmodel.DateofBirth,
                        UserId = user.Id
                    };
                  
                    if (!await roleManager.RoleExistsAsync("Patient"))
                    {
                        await roleManager.CreateAsync(new IdentityRole("Patient"));
                    }
                    await userManager.AddToRoleAsync(user, "Patient");
                    await patientService.AddAsync(patientDTO);
                    return RedirectToAction("Login");
                }

                ModelState.AddModelError("", "Data is invalid please try again!");
            }
         

           

            return View(userviewmodel);
        }


        [HttpGet]
        public IActionResult Login() {

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel loginViewModel)
        {
            if (ModelState.IsValid) {

                var email = loginViewModel.FullName + "@gmail.com";
                var userexist = await userManager.FindByEmailAsync(email);
                if (userexist != null)
                {

                    var userpassword = await userManager.CheckPasswordAsync(userexist, loginViewModel.Password);
                    if (userpassword)
                    {

                        var usersignin = await signInManager.PasswordSignInAsync(userexist, loginViewModel.Password, loginViewModel.RememberMe, false);
                        if (usersignin.Succeeded)
                        {
                           
                          
                            var userRole = userexist.RoleName;
                            TempData["SuccessMessage"] = "Login Successfully!";


                            switch (userRole)
                            {
                                case "Admin":
                                 
                                    return RedirectToAction("Index", "Doctor", new { area = "Admin" });

                                case "Patient":
                                  
                                    return RedirectToAction("MyAppointments", "Appointment", new { area = "Patient" });

                                case "Doctor":
                                  
                                    return RedirectToAction("Dashboard", "DoctorRole", new { area = "Doctor" });

                                default:
                                    return View(loginViewModel);
                            }

                        }
                        ModelState.AddModelError("", "Something went wrong!");
                    }

                    ModelState.AddModelError("", "User Password not exist in System Please Register!");
                }

                ModelState.AddModelError("", "User not exist in System Please Register!");

            }
           
            return View(loginViewModel);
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
