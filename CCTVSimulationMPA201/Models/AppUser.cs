using Microsoft.AspNetCore.Identity;

namespace CCTVSimulationMPA201.Models
{
    public class AppUser : IdentityUser
    {
        public string Fullname { get; set; }
    }
}
