using Microsoft.AspNetCore.Identity;
namespace ClinicManagementSystem.DAL.presistence.models
{
    public class User:IdentityUser
    {
        public string FirstName { get; set; } = null!;

        public string LastName { get; set; } = null!;

        public Gender Gender { get; set; }
        public string RoleName { get; set; } 
    }
}
