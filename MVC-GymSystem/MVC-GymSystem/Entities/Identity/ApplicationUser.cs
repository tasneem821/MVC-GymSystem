using Microsoft.AspNetCore.Identity;

namespace MVC_GymSystem.Entities.Identity
{
    public class ApplicationUser : IdentityUser
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        
    }
}
